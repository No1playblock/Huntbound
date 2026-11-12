#!/usr/bin/env python3
"""Read-only Unity source preflight; no Unity or third-party Python packages.

Checks the first enabled build scene's direct GUID references, not transitive
asset dependencies, local fileIDs, compilation, imports, or Android runtime.
Exit 0: checked scope passes; 1: source error; 2: unresolved offline references.
Only the project's block scene list and scalar settings format are supported.
"""
import argparse
from pathlib import Path
import re
import subprocess
import sys

GUID = r"[0-9a-fA-F]{32}"
# Unity serialized built-in resource namespaces (not project asset GUIDs).
BUILTINS = {"0" * 32, "0000000000000000e000000000000000",
            "0000000000000000f000000000000000"}


def read(path):
    return path.read_text(encoding="utf-8-sig")


def scalar(text, key):
    values = re.findall(r"^[ \t]*" + re.escape(key) + r":[ \t]*([^\n]*)$", text, re.M)
    if len(values) != 1:
        raise ValueError(f"Expected one scalar {key}, found {len(values)}")
    value = values[0].strip().strip('"').strip("'")
    if not value:
        raise ValueError(f"Empty scalar {key}")
    return value


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", type=Path, default=Path("Huntbound"))
    parser.add_argument("--expect-unity")
    parser.add_argument("--expect-android-id")
    parser.add_argument("--expect-min-api", type=int)
    parser.add_argument("--expect-architectures", type=int, help="Unity architecture bitmask")
    args = parser.parse_args()
    project = args.project.resolve()
    errors, unresolved = [], []
    root = Path(subprocess.check_output(
        ["git", "-C", str(project), "rev-parse", "--show-toplevel"], text=True).strip())
    tracked = {root / p for p in subprocess.check_output(
        ["git", "-C", str(root), "ls-files", "-z"], text=True).split("\0") if p}
    settings = read(project / "ProjectSettings/ProjectSettings.asset")
    identifiers = re.search(r"^  applicationIdentifier:\n((?:    [^\n]*\n)+)", settings, re.M)
    if not identifiers:
        raise ValueError("Unsupported applicationIdentifier block")
    observed = {
        "unity": scalar(read(project / "ProjectSettings/ProjectVersion.txt"), "m_EditorVersion"),
        "android_id": scalar(identifiers[1], "Android"),
        "min_api": int(scalar(settings, "AndroidMinSdkVersion")),
        "architectures": int(scalar(settings, "AndroidTargetArchitectures")),
    }
    for key, value in observed.items():
        print(f"SETTING {key}={value}")
        expected = getattr(args, "expect_" + key)
        if expected is not None and expected != value:
            errors.append(f"{key}: expected {expected}, observed {value}")
    print("SETTING target_api=" + scalar(settings, "AndroidTargetSdkVersion") +
          " (0=automatic; actual build API unverified)")
    print("INFO architecture bits: 1=ARMv7, 2=ARM64, 4=x86, 8=x86_64")

    build = read(project / "ProjectSettings/EditorBuildSettings.asset")
    section = re.search(r"^  m_Scenes:\n(.*?)(?=^  \w|\Z)", build, re.M | re.S)
    if not section:
        raise ValueError("Unsupported m_Scenes block")
    entries = re.findall(r"^  - enabled: ([01])\n    path: ([^\n]+)\n    guid: (" + GUID + r")\s*$", section[1], re.M)
    if len(entries) != len(re.findall(r"^  - ", section[1], re.M)):
        raise ValueError("Unsupported build scene entry format")
    enabled = [entry for entry in entries if entry[0] == "1"]
    if not enabled:
        raise ValueError("No enabled start scene")
    _, scene_path, scene_guid = enabled[0]
    scene = (project / scene_path).resolve()
    if not scene.is_relative_to(project / "Assets") or scene.suffix != ".unity":
        raise ValueError("Start scene must be a .unity file inside Assets")
    print(f"START_SCENE {scene_path} guid={scene_guid}")
    meta = Path(str(scene) + ".meta")
    if scene not in tracked or meta not in tracked or not scene.is_file() or not meta.is_file():
        raise ValueError("Start scene and its .meta must exist and be tracked")
    if scalar(read(meta), "guid").lower() != scene_guid.lower():
        errors.append("Start scene .meta GUID differs from EditorBuildSettings")

    assets, packages = {}, {}
    for path in sorted(tracked):
        if path.suffix != ".meta" or not path.is_relative_to(project / "Assets"):
            continue
        if not path.is_file():
            # Index metadata preserves ownership when a tracked .meta was removed.
            content = subprocess.check_output(
                ["git", "-C", str(root), "show", ":" + path.relative_to(root).as_posix()], text=True)
        else:
            content = read(path)
        guid = scalar(content, "guid").lower()
        if guid in assets:
            errors.append(f"Duplicate project GUID {guid}: {assets[guid]}, {path}")
        assets[guid] = path
    # Only available package source is evidence; absent package caches prove nothing.
    for base in (project / "Packages", project / "Library/PackageCache"):
        if base.is_dir():
            for path in sorted(base.rglob("*.meta")):
                match = re.search(r"^guid: (" + GUID + r")$", read(path), re.M)
                if match:
                    packages[match[1].lower()] = path
    refs = sorted({g.lower() for g in re.findall(r"\bguid:\s*(" + GUID + r")\b", read(scene))})
    counts = dict(project=0, builtin=0, package=0)
    for guid in refs:
        if guid in BUILTINS:
            counts["builtin"] += 1
        elif guid in assets:
            path = assets[guid]
            asset = path.with_suffix("")
            if not path.is_file() or not asset.exists() or (asset.is_file() and asset not in tracked):
                errors.append(f"Missing/untracked project asset or .meta: {guid} {path.relative_to(root)}")
            else:
                counts["project"] += 1
        elif guid in packages:
            counts["package"] += 1
            print(f"PACKAGE_SOURCE {guid} {packages[guid].relative_to(project)} (import unverified)")
        else:
            unresolved.append(guid)
            print(f"UNRESOLVED_OFFLINE {guid}: no tracked Assets .meta or available package source; ownership unknown")
    print(f"REFERENCES unique={len(refs)} " + " ".join(f"{k}={v}" for k, v in counts.items()))
    for error in errors:
        print("ERROR " + error)
    print(f"RESULT errors={len(errors)} unresolved_offline={len(unresolved)}; source scope only")
    return 1 if errors else 2 if unresolved else 0


if __name__ == "__main__":
    try:
        sys.exit(main())
    except (OSError, ValueError, subprocess.CalledProcessError) as exc:
        print(f"ERROR {exc}", file=sys.stderr)
        sys.exit(1)
