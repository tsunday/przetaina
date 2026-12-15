# Przetaina QA handover

The story update is in the local working tree, based on `main` at `5154a08`. Verify the current working tree, including untracked story scripts and resources. Use Unity **6000.3.26f1** and open `Assets/Scenes/Przetaina.unity`. The [acceptance criteria in GameSpec.md](GameSpec.md#kryteria-odbioru-wersji-fabularnej) define the expected player experience.

## Last verified snapshot

| Check | Result |
| --- | --- |
| EditMode | 16/16 passed |
| PlayMode | 5/5 passed with audio muted |
| PlayMode line coverage for `Przetaina.Runtime` | 95.46% (442/463 lines), above the 80% CI threshold |
| Desktop visual acceptance | Pending. The temporary capture script failed to compile because the snapshot lacked the `ScreenCapture` module. The retry was interrupted before producing a player or captures. |

These results apply to the snapshot tested at approximately 08:49 CET on 15 December 2026. The current working tree differs in `ForestGame.cs`, `StoryWorld.cs`, the scene, the stylesheet and the PlayMode suite. It now includes a sixth PlayMode test for the lights approaching the ford and stopping when the bell is lifted. Rerun both suites and measure coverage on the current revision. Reports from the earlier run are local to this Mac.

- [EditMode NUnit report](/private/tmp/przetaina-qa.mqJxiC8U/edit.xml)
- [PlayMode NUnit report](/private/tmp/przetaina-qa.mqJxiC8U/play.xml)
- [Cobertura line coverage](/private/tmp/przetaina-qa.mqJxiC8U/coverage/Report/Cobertura.xml)

## Verify the current version

1. In Unity Test Runner, run EditMode and PlayMode. For coverage, use a separate PlayMode run with debug code optimization and `generateAdditionalReports;assemblyFilters:+Przetaina.Runtime`. Confirm that all project tests pass and that the `Przetaina.Runtime` entry in Cobertura reports at least 80% line coverage. The [CI workflow](.github/workflows/unity-suite.yml) defines the same checks.
2. Build the desktop player through **File → Build Profiles**. Mute audio, use a fresh save slot and drive the game with the actual mouse and keyboard. At the menu, **Wczytaj** should be disabled. Choose **Start gry**, bypass the oak and hut, then try **E** at the ford. The bell should stay in place. Return to the oak and complete the landmarks in order. Check that the **E** prompts, landmarks, tablet markings and updated goals are legible, and that holding or repeating **E** advances each action once.
3. Before taking the bell, watch the three lights move towards the bank. After pickup, check that they stop, the bell appears at the edge of the frame, and the camera and **S / ↓** prompt point towards the village. Save mid-return with **Zapisz i wróć**, relaunch the player and choose **Wczytaj**. Repeat using **Esc**. Position, camera direction, carried bell and goal should be restored. Also close the app mid-walk and check that reopening restores progress.
4. Hang the bell at the oak and interrupt the finale with **Esc** before the third pilgrim crosses. Loading should let the player ring the bell again. On the full muted run, check that the fog clears, the pilgrims become visible and **Wszyscy wrócili** appears only after the third pilgrim passes the oak. Check that **Wczytaj** restores the completed scene with the bell on the hook, **Start gry** begins at the empty hook, and **Zakończ** closes the desktop player.

The automated PlayMode scenarios exercise menu events and call game methods directly. The desktop pass covers physical input, the app closing and relaunching, and visual readability in the rendered player. Report the tested revision, build platform and resolution, suite counts, coverage, and any issue with its reproduction steps, expected result and observed result.
