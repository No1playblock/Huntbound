# Independent .NET check. Unity's native JsonUtility is substituted only in this temporary
# harness; run the Editor menu verifier separately for native Unity serialization coverage.
param([string] $LegacySnapshotPath, [string] $OutputRoot)
$ErrorActionPreference = 'Stop'
$growthSource = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$deliverySource = [IO.Path]::GetFullPath((Join-Path $growthSource '..'))
$assetsRoot = [IO.Path]::GetFullPath((Join-Path $deliverySource '../..'))
$verifierSource = Join-Path $assetsRoot 'Editor/Delivery/DeliveryGrowthLedgerVerify.cs'
$growthHarnessRoot = Join-Path $(if ($OutputRoot) { [IO.Path]::GetFullPath($OutputRoot) } else { [IO.Path]::GetTempPath() }) ('growth-headless-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $growthHarnessRoot | Out-Null
function XmlPath([string] $value) { [Security.SecurityElement]::Escape($value) }
$growthFiles = XmlPath (Join-Path $growthSource '*.cs')
$storeFile = XmlPath (Join-Path $deliverySource 'DeliveryProgressStore.cs')
$verifyFile = XmlPath $verifierSource
$maintenanceFile = XmlPath (Join-Path $assetsRoot 'Editor/Delivery/DeliveryGrowthMaintenanceVerify.cs')
$growthProject = @"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>disable</ImplicitUsings><Nullable>disable</Nullable></PropertyGroup>
  <ItemGroup>
    <Compile Include="$growthFiles" Link="Growth/%(Filename)%(Extension)" />
    <Compile Include="$storeFile" Link="DeliveryProgressStore.cs" />
    <Compile Include="$verifyFile" Link="DeliveryGrowthLedgerVerify.cs" />
    <Compile Include="$maintenanceFile" Link="DeliveryGrowthMaintenanceVerify.cs" />
  </ItemGroup>
</Project>
"@
Set-Content -LiteralPath (Join-Path $growthHarnessRoot 'Verify.csproj') -Value $growthProject
Set-Content -LiteralPath (Join-Path $growthHarnessRoot 'NuGet.Config') -Value '<configuration><packageSources><clear /></packageSources></configuration>'
$growthShim = @'
using System;
using System.Text.Json;
namespace UnityEngine {
public static class Application { public static string persistentDataPath => System.IO.Path.GetTempPath(); }
public static class JsonUtility {
private static readonly JsonSerializerOptions Options = new() { IncludeFields = true, IgnoreReadOnlyProperties = true };
public static string ToJson(object value) => JsonSerializer.Serialize(value, value.GetType(), Options);
public static T FromJson<T>(string text) => JsonSerializer.Deserialize<T>(text, Options);
}
}
public static class Program { public static void Main(string[] args) {
var json = System.IO.File.ReadAllText(args[0]);
Console.WriteLine(DeliveryGrowthLedgerVerify.RunAll(json));
Console.WriteLine(DeliveryGrowthMaintenanceVerify.RunAll(json, args.Length > 1 && !string.IsNullOrEmpty(args[1]) ? System.IO.File.ReadAllText(args[1]) : null));
} }
'@
Set-Content -LiteralPath (Join-Path $growthHarnessRoot 'Program.cs') -Value $growthShim
$growthOutput = & dotnet run --project (Join-Path $growthHarnessRoot 'Verify.csproj') --configuration Release -- (Join-Path $assetsRoot 'Resources/Delivery/Growth/InitialContract.json') $LegacySnapshotPath 2>&1
$growthExitCode = $LASTEXITCODE
$growthOutput | Set-Content -LiteralPath (Join-Path $growthHarnessRoot 'verification.log')
$growthOutput | Write-Output
Write-Output ('Harness/log: ' + $growthHarnessRoot)
if ($growthExitCode -ne 0) { throw "Growth verification exited $growthExitCode" }
