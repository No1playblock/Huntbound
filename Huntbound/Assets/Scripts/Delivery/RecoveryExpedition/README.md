# Recovery expedition prototype (CODE-082)

Pure C# coordinator for the DES-064 five-room route. No Unity resource loading,
combat ticks, product entry, entitlement lookup, reward quantity or ledger calls.
`Verification/B1.fixture.json` is test input, not an enabled product definition.

## Boundary

- Construct `RecoveryRun(definition, start)` with an independently trusted
  profile/run/seed and frozen loadout. Definition and start objects are copied.
- Dispatch decisions using the current `RecoveryToken`. Every accepted command
  changes its revision; entering another node also changes its entry ID. Stale,
  duplicate, cross-run and wrong-encounter commands cannot advance the route.
- A future combat adapter owns live health, stored-action validation and proving
  every enemy is dead. `FinishBattle` consumes its trusted end-of-room result;
  this coordinator cannot prove an actual battle was won. `EffectiveStats` is a
  derived stat snapshot for that adapter, not a second combat implementation.
- Generate the approach and offered buffs once with content-hashed, named PRNG
  streams. There is no reward RNG here. `generatorVersion=1` identifies the
  SHA-256 seeded xorshift32 algorithm. Identical seeds/definitions reproduce
  choices independently of frame count, UI reads, run ID or route choice.
- `Capture` returns an independent event journal and derived summary. `Restore`
  replays legal decisions and compares summary, seed and loadout against the
  owner's expected identity. A persisted file still needs integrity/CAS/version
  policy from its storage owner. This is validation, not cryptographic authority.
- Restoring a route checkpoint is not resuming a live battle. It contains only
  last accepted room-boundary HP; enemy state/timers/animation are absent. Before
  any future Product startup, call `ResolveInterruptedExploration` to abandon an
  interrupted active expedition under DES-063, clearing temporary effects and
  carry. Eligible state remains available for explicit same-run settlement.
- Eligibility has no payout. A future owner calls `CloseAfterExternalCommit`
  only after its own durable completion receipt, to release temporary state.
  This method neither verifies a ledger receipt nor grants any item.

## Verification

`DeliveryRecoveryExpeditionVerify.RunAll` accepts a definition and caller-owned
serializer round trips. The .NET harness uses System.Text.Json; the isolated
Unity entry uses native JsonUtility. Tests report synthetic battle-end outcomes,
not gameplay completion or balance. Native `Run` is guarded to CODE-082 evidence.
No source in this folder references CODE-081 or mutates any existing profile.
