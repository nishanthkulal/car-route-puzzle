using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using CarRoutePuzzle.Gameplay;

namespace CarRoutePuzzle.EditorTools
{
    public class LevelValidatorWindow : EditorWindow
    {
        private Vector2 _scroll;
        private readonly List<string> _reportLines = new List<string>();
        private int _passCount;
        private int _failCount;

        [MenuItem("Car Route Puzzle/Level Validator")]
        public static void Open()
        {
            GetWindow<LevelValidatorWindow>("Level Validator");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Car Route Puzzle — 50-Level Solvability & Integrity Validator", EditorStyles.boldLabel);
            EditorGUILayout.Space(6);

            if (GUILayout.Button("Validate All Levels in LevelDatabase", GUILayout.Height(34)))
            {
                RunValidation();
            }

            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField($"Passed: {_passCount}   |   Failed: {_failCount}", EditorStyles.boldLabel);

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (string line in _reportLines)
            {
                EditorGUILayout.LabelField(line, EditorStyles.wordWrappedLabel);
            }
            EditorGUILayout.EndScrollView();
        }

        private void RunValidation()
        {
            _reportLines.Clear();
            _passCount = 0;
            _failCount = 0;

            var db = AssetDatabase.LoadAssetAtPath<LevelDatabase>("Assets/_Game/Resources/LevelDatabase.asset");
            if (db == null || db.levels == null || db.levels.Count == 0)
            {
                _reportLines.Add("ERROR: LevelDatabase not found or empty at Assets/_Game/Resources/LevelDatabase.asset");
                _failCount = 1;
                return;
            }

            foreach (var lv in db.levels)
            {
                if (lv == null)
                {
                    _failCount++;
                    _reportLines.Add("FAIL: Null LevelData entry in LevelDatabase.");
                    continue;
                }

                if (!PathValidator.ValidateLevelStructure(lv, out var errors))
                {
                    _failCount++;
                    _reportLines.Add($"FAIL Level {lv.levelId} ({lv.levelTitle}): {string.Join("; ", errors)}");
                    continue;
                }

                var board = new PuzzleBoardState(lv);
                if (PathFinder.FindValidPath(board).isValid)
                {
                    _failCount++;
                    _reportLines.Add($"FAIL Level {lv.levelId} ({lv.levelTitle}): Already solved in initial state!");
                    continue;
                }

                var hint = HintSystem.FindNextBestMove(board, 60000);
                if (!hint.found)
                {
                    _failCount++;
                    _reportLines.Add($"FAIL Level {lv.levelId} ({lv.levelTitle}): Unsolvable within BFS search limit.");
                    continue;
                }

                if (lv.moveLimit > 0 && hint.estimatedMovesToSolve > lv.moveLimit)
                {
                    _failCount++;
                    _reportLines.Add($"FAIL Level {lv.levelId} ({lv.levelTitle}): Optimal moves ({hint.estimatedMovesToSolve}) exceeds moveLimit ({lv.moveLimit}).");
                    continue;
                }

                _passCount++;
                _reportLines.Add($"PASS Level {lv.levelId:D2} [{lv.gridWidth}x{lv.gridHeight}] '{lv.levelTitle}' — Optimal: {hint.estimatedMovesToSolve} moves");
            }
        }

        public static bool ValidateAllLevelsSilent(out string summary)
        {
            var db = AssetDatabase.LoadAssetAtPath<LevelDatabase>("Assets/_Game/Resources/LevelDatabase.asset");
            if (db == null)
            {
                summary = "Missing LevelDatabase";
                return false;
            }

            int passed = 0;
            int failed = 0;
            var sb = new System.Text.StringBuilder();

            foreach (var lv in db.levels)
            {
                List<string> errs = null;
                if (lv == null || !PathValidator.ValidateLevelStructure(lv, out errs))
                {
                    failed++;
                    sb.AppendLine($"FAIL LV {(lv ? lv.levelId : -1)}: {(errs != null ? string.Join(",", errs) : "null")}");
                    continue;
                }

                var board = new PuzzleBoardState(lv);
                var hint = HintSystem.FindNextBestMove(board, 60000);
                if (!hint.found || (lv.moveLimit > 0 && hint.estimatedMovesToSolve > lv.moveLimit))
                {
                    failed++;
                    sb.AppendLine($"FAIL LV {lv.levelId}: solvable={hint.found}, opt={hint.estimatedMovesToSolve}, limit={lv.moveLimit}");
                    continue;
                }
                passed++;
            }

            summary = $"Validated {passed + failed} levels: {passed} passed, {failed} failed.\n{sb}";
            return failed == 0 && passed == 50;
        }
    }
}
