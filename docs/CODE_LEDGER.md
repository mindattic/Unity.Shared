# Code ledger: Unity.Shared

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger Unity.Shared`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 23 of 23 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `tests/Core.Tests/HeadlessTests.cs` | MAU-T18 | assigned | tests of Headless |
| `tests/Core.Tests/JsonTests.cs` | MAU-T39 | assigned | codec tests |
| `tests/Core.Tests/ProfilesFacadeTests.cs` | MAU-T39 | assigned | facade tests (the mute tests moved to SessionSwitchesTests, MAU-T42) |
| `tests/Core.Tests/ProfileStoreTests.cs` | MAU-T39 | assigned | store tests |
| `tests/Core.Tests/RgbColorTests.cs` | MAU-T39 | assigned | colour tests |
| `tests/Core.Tests/SessionSwitchesTests.cs` | MAU-T42 | assigned | session mute, switch parsing and the obsolete Profiles forwarders |
| `tests/Core.Tests/SettingsTests.cs` | MAU-T39 | assigned | settings tests |
| `tests/Core.Tests/TempFolder.cs` | MAU-T39 | assigned | test helper (used by the store and facade tests) |
| `tools/Start-Headless.ps1` | MAU-T18 | assigned | launcher for a headless player |
| `unity/com.mindattic.unity.shared/Runtime/Core/Headless.cs` | MAU-T18 | assigned | headless switch, Activated, ready line |
| `unity/com.mindattic.unity.shared/Runtime/Core/Json/` | MAU-T39 | assigned | MiniJson codec and JsonObject: S1.1.1 and its hardening S1.1.2, one feature (R1) |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/AtomicFile.cs` | MAU-T39 | assigned | atomic writes of settings.json |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/CommonSettings.cs` | MAU-T39 | assigned | the shared settings keys; reads the session mute as its contract (after MAU-T42 from the new owner) |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/Profiles.cs` | MAU-T39 | assigned | the profiles facade and root override; mute members are obsolete forwarders to SessionSwitches (MAU-T42) until after release 2 |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/ProfileSettings.cs` | MAU-T39 | assigned | one profile's settings document (v1) |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/ProfileStore.cs` | MAU-T39 | assigned | the profile folder, names and .bad-<UTC> recovery; history credit MAU-T17 was the hardening only |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/RgbColor.cs` | MAU-T39 | assigned | the profile colour value |
| `unity/com.mindattic.unity.shared/Runtime/Core/SessionSwitches.cs` | MAU-T42 | assigned | the session mute and the one env/argument parser (F1.2) |
| `unity/com.mindattic.unity.shared/Runtime/HeadlessBootstrap.cs` | MAU-T18 | assigned | Unity side of headless mode |
| `unity/com.mindattic.unity.shared/Runtime/ProfilesBootstrap.cs` | MAU-T39 | assigned | roots the store at persistentDataPath |
| `unity/com.mindattic.unity.shared/Runtime/SessionSwitchesBootstrap.cs` | MAU-T42 | assigned | applies -muted / MINDATTIC_CLI_MUTED before the first scene |
| `unity/com.mindattic.unity.shared/Runtime/UnityColorExtensions.cs` | MAU-T39 | assigned | Unity colour conversions for the profile colour |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `tests/Core.Tests/HeadlessTests.cs` | accounted | MAU-T18 | assigned |  |
| `tests/Core.Tests/JsonTests.cs` | accounted | MAU-T39 | assigned |  |
| `tests/Core.Tests/ProfilesFacadeTests.cs` | accounted | MAU-T39 | assigned |  |
| `tests/Core.Tests/ProfileStoreTests.cs` | accounted | MAU-T39 | assigned |  |
| `tests/Core.Tests/RgbColorTests.cs` | accounted | MAU-T39 | assigned |  |
| `tests/Core.Tests/SessionSwitchesTests.cs` | accounted | MAU-T42 | assigned |  |
| `tests/Core.Tests/SettingsTests.cs` | accounted | MAU-T39 | assigned |  |
| `tests/Core.Tests/TempFolder.cs` | accounted | MAU-T39 | assigned |  |
| `tools/Start-Headless.ps1` | accounted | MAU-T18 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Headless.cs` | accounted | MAU-T18 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Json/JsonObject.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Json/MiniJson.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/AtomicFile.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/CommonSettings.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/Profiles.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/ProfileSettings.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/ProfileStore.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/Profiles/RgbColor.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/Core/SessionSwitches.cs` | accounted | MAU-T42 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/HeadlessBootstrap.cs` | accounted | MAU-T18 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/ProfilesBootstrap.cs` | accounted | MAU-T39 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/SessionSwitchesBootstrap.cs` | accounted | MAU-T42 | assigned |  |
| `unity/com.mindattic.unity.shared/Runtime/UnityColorExtensions.cs` | accounted | MAU-T39 | assigned |  |
