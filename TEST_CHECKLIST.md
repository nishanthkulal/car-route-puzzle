# Car Route Puzzle — Test & Verification Checklist

## Automated EditMode Unit & Level Validation Tests
Located in `Assets/_Game/Tests/Editor/PuzzleCoreTests.cs` (run via **Window → General → Test Runner → EditMode → Run All** or Unity batchmode `-runTests -testPlatform EditMode`):
- [ ] `RoadConnection_ValidatesSymmetryCorrectly`: Verifies bidirectional joint matching and rejects mismatched junctions.
- [ ] `PathFinder_AvoidsCycles_AndEnforcesOneWayDirection`: Verifies cycle termination and directional enforcement on One-Way roads.
- [ ] `PathFinder_EnforcesRequiredSegments`: Verifies Start-to-End paths must traverse all `RequiredSegment` tiles.
- [ ] `BoardState_SlideRange_RespectsAxisObstaclesAndWater`: Verifies axis locking, obstacle collision prevention, and `WaterGap` restrictions for non-Bridge tiles.
- [ ] `UnlockSwitch_And_MoveHistoryUndo_RestoresExactState`: Verifies `UnlockSwitch` unlocks linked `Locked` blocks and `MoveHistory` Undo restores exact positions and re-locks.
- [ ] `SaveManager_HandlesCorruptedJson_AndPersistsProgress`: Verifies fallback on corrupted JSON, persistence of stars/best moves/highest unlocked level, and audio settings.
- [ ] `All50BuiltinLevels_AreStructurallyValid_NonTrivial_AndSolvable`: Runs `PathValidator.ValidateLevelStructure` and `HintSystem.FindNextBestMove` BFS across all 50 levels.

## Manual Gameplay & Device QA Checklist
1. **Launch & Main Menu**:
   - [ ] App opens into `MainMenu` scene in Portrait orientation.
   - [ ] Play button launches the highest unlocked level (`Level 1` initially).
   - [ ] Sound & Music toggles immediately mute/unmute and persist after app restart.
   - [ ] Level Select displays all 50 levels; Levels 2–50 are locked initially; completed levels display earned 1–3 stars.
2. **Core Sliding & Pathing**:
   - [ ] Level 1 Tutorial displays 4 clear steps and supports **Skip** and **Got It**.
   - [ ] Blocks drag smoothly along Horizontal or Vertical axes with touch and mouse, never overlapping or exiting grid bounds.
   - [ ] Undo restores previous block position, decrements move count, and restores prior lock states.
   - [ ] Restart restores initial board state and resets move counter to 0.
   - [ ] Hint highlights the next optimal block and destination cell.
   - [ ] When a valid Start-to-End path is formed, input locks, car drives along actual road turns/junctions, and Level Complete panel triggers once.
3. **Special Mechanics Progression**:
   - [ ] Levels 11–15: Movable T/Cross-junctions link branches cleanly.
   - [ ] Levels 16–20: Locked blocks shake until Key/Switch tile connects to Start.
   - [ ] Levels 21–25: One-Way arrows block reverse traversal.
   - [ ] Levels 26–30: Water channels block normal tiles and allow Bridge tiles.
   - [ ] Levels 31–35: Move limit triggers Out-of-Moves panel with Retry / Undo / +3 Moves (Rewarded Ad).
   - [ ] Levels 36–40: Path requires visiting all golden Required checkpoints.
   - [ ] Levels 41–50: Bonus purple gems award bonus flag; combined mechanics function seamlessly.
4. **Responsive UI, Safe Area & AdMob**:
   - [ ] Verify in **Unity Device Simulator** across 16:9 (1080x1920), 18:9, 19.5:9 (iPhone notch), 20:9, and 21:9 aspect ratios.
   - [ ] Confirm grid sizes 4x4 through 8x8 remain centered, square, and never overlap Top HUD, bottom controls, or the reserved bottom AdMob banner strip.
   - [ ] Test Application Pause / Resume and restart to verify JSON save integrity.
