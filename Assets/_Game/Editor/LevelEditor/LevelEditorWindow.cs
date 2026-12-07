using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using CarRoutePuzzle.Gameplay;

namespace CarRoutePuzzle.EditorTools
{
    /// <summary>
    /// Visual Editor tool allowing designers to inspect, edit, test-solve, and add new levels without writing code.
    /// </summary>
    public class LevelEditorWindow : EditorWindow
    {
        private LevelData _level;
        private Vector2 _scroll;
        private string _validationStatus = "";

        [MenuItem("Car Route Puzzle/Level Editor")]
        public static void Open()
        {
            GetWindow<LevelEditorWindow>("Level Editor");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Car Route Puzzle — Level Editor", EditorStyles.boldLabel);
            _level = (LevelData)EditorGUILayout.ObjectField("Level Asset", _level, typeof(LevelData), false);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Create New Level Asset"))
            {
                CreateNewLevelAsset();
            }
            if (_level != null && GUILayout.Button("Validate & Test Solve"))
            {
                TestSolveCurrent();
            }
            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(_validationStatus))
            {
                EditorGUILayout.HelpBox(_validationStatus, MessageType.Info);
            }

            if (_level == null) return;

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            SerializedObject so = new SerializedObject(_level);
            so.Update();
            EditorGUILayout.PropertyField(so.FindProperty("levelId"));
            EditorGUILayout.PropertyField(so.FindProperty("levelTitle"));
            EditorGUILayout.PropertyField(so.FindProperty("gridWidth"));
            EditorGUILayout.PropertyField(so.FindProperty("gridHeight"));
            EditorGUILayout.PropertyField(so.FindProperty("startPos"));
            EditorGUILayout.PropertyField(so.FindProperty("startExitDirection"));
            EditorGUILayout.PropertyField(so.FindProperty("endPos"));
            EditorGUILayout.PropertyField(so.FindProperty("endEntryDirection"));
            EditorGUILayout.PropertyField(so.FindProperty("moveLimit"));
            EditorGUILayout.PropertyField(so.FindProperty("star3Moves"));
            EditorGUILayout.PropertyField(so.FindProperty("star2Moves"));
            EditorGUILayout.PropertyField(so.FindProperty("star1Moves"));
            EditorGUILayout.PropertyField(so.FindProperty("tutorialText"));
            EditorGUILayout.PropertyField(so.FindProperty("waterCells"), true);
            EditorGUILayout.PropertyField(so.FindProperty("blocks"), true);
            if (so.ApplyModifiedProperties())
            {
                EditorUtility.SetDirty(_level);
            }
            EditorGUILayout.EndScrollView();
        }

        private void CreateNewLevelAsset()
        {
            var db = AssetDatabase.LoadAssetAtPath<LevelDatabase>("Assets/_Game/Resources/LevelDatabase.asset");
            int nextId = db != null ? db.levels.Count + 1 : 51;

            var asset = CreateInstance<LevelData>();
            asset.levelId = nextId;
            asset.levelTitle = $"Level {nextId}";
            asset.gridWidth = 5;
            asset.gridHeight = 5;
            asset.blocks = new List<BlockDefinition>
            {
                new BlockDefinition { id = 1, gridPos = new Vector2Int(1, 2), roadShape = RoadShapeType.StraightH, movementAxis = MovementAxis.Horizontal }
            };

            string path = $"Assets/_Game/ScriptableObjects/Levels/Level_{nextId:D2}.asset";
            AssetDatabase.CreateAsset(asset, path);
            if (db != null)
            {
                db.levels.Add(asset);
                EditorUtility.SetDirty(db);
            }
            AssetDatabase.SaveAssets();
            _level = asset;
        }

        private void TestSolveCurrent()
        {
            if (!PathValidator.ValidateLevelStructure(_level, out var errors))
            {
                _validationStatus = "Structure Errors:\n" + string.Join("\n", errors);
                return;
            }
            var board = new PuzzleBoardState(_level);
            if (PathFinder.FindValidPath(board).isValid)
            {
                _validationStatus = "Note: Level is already solved in its starting layout.";
                return;
            }
            var hint = HintSystem.FindNextBestMove(board, 60000);
            _validationStatus = hint.found
                ? $"SOLVABLE! Optimal moves: {hint.estimatedMovesToSolve}. First move: Block #{hint.blockId} -> {hint.toPos}."
                : "UNSOLVABLE within 60,000 BFS states.";
        }
    }
}
