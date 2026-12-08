
/////////////////////////////
// Author: Alexy HOUBLOUP  //
// Code Milestone Gold     //
/////////////////////////////

using UnityEditor;
using UnityEngine;

namespace Com.IsartDigital.Rush
{
    public class LevelGen : EditorWindow
    {
        private Transform mapContainer;
        private TextAsset levelJson;

        private string levelName = DEFAULT_LEVEL_NAME;

        private int levelID = 1;

        private float cameraDistance = 15f;

        private const string MENU_PATH = "Rush/LevelGen";
        private const string WINDOW_TITLE = "Level Gen";
        private const string DEFAULT_LEVEL_NAME = "Level_1";
        private const string PREFAB_FOLDER_PATH = "Assets/Prefab/Gameplay/";

        private const string LABEL_CONTAINER = "Container";
        private const string LABEL_LEVEL_JSON = "Level JSON";
        private const string LABEL_LEVEL_NAME = "Level Name";
        private const string LABEL_LEVEL_ID = "Level ID";
        private const string LABEL_CAMERA_DISTANCE = "Camera Distance";
        private const string LABEL_SAVE_BUTTON = "Save";
        private const string LABEL_LOAD_BUTTON = "Load";

        private const string WARNING_CONTAINER_MISSING = "Container missing";
        private const string WARNING_LEVEL_NAME_EMPTY = "Level name empty";
        private const string WARNING_LEVEL_JSON_MISSING = "Level JSON missing";
        private const string WARNING_LEVEL_JSON_INVALID = "Invalid level JSON";

        [MenuItem(MENU_PATH)]
        public static void ShowWindow()
        {
            GetWindow<LevelGen>(WINDOW_TITLE);
        }

        private void OnGUI()
        {
            mapContainer = (Transform)EditorGUILayout.ObjectField(LABEL_CONTAINER, mapContainer, typeof(Transform), true);
            levelJson = (TextAsset)EditorGUILayout.ObjectField(LABEL_LEVEL_JSON, levelJson, typeof(TextAsset), false);
            levelName = EditorGUILayout.TextField(LABEL_LEVEL_NAME, levelName);
            levelID = EditorGUILayout.IntField(LABEL_LEVEL_ID, levelID);
            cameraDistance = EditorGUILayout.FloatField(LABEL_CAMERA_DISTANCE, cameraDistance);

            EditorGUILayout.Space();

            if (GUILayout.Button(LABEL_SAVE_BUTTON))
                SaveMap();

            if (GUILayout.Button(LABEL_LOAD_BUTTON))
                LoadMap();
        }

        private void SaveMap()
        {
            if (!CanSave())
                return;

            LevelData lLevelData = BuildLevelData();
            LevelSerializer.SaveToFile(lLevelData);
            AssetDatabase.Refresh();
        }

        private void LoadMap()
        {
            if (!CanLoad())
                return;

            LevelData lLevelData = JsonUtility.FromJson<LevelData>(levelJson.text);

            if (lLevelData == null)
            {
                Debug.LogWarning(WARNING_LEVEL_JSON_INVALID);
                return;
            }

            levelName = lLevelData.levelName;
            levelID = lLevelData.levelID;
            cameraDistance = lLevelData.cameraDistance;

            ClearContainer();

            foreach (BlockData lBlockData in lLevelData.blocks)
            {
                BlockBehavior lPrefab = AssetDatabase.LoadAssetAtPath<BlockBehavior>($"{PREFAB_FOLDER_PATH}{lBlockData.prefabName}.prefab");
                
                if (lPrefab == null)
                    continue;

                BlockBehavior lNewBlock = (BlockBehavior)PrefabUtility.InstantiatePrefab(lPrefab, mapContainer);
                lNewBlock.transform.position = lBlockData.gridPosition;
                LevelBuilder.ApplyDataToBlock(lNewBlock, lBlockData);
            }
        }

        private bool CanLoad()
        {
            if (mapContainer == null)
            {
                Debug.LogWarning(WARNING_CONTAINER_MISSING);
                return false;
            }

            if (levelJson == null)
            {
                Debug.LogWarning(WARNING_LEVEL_JSON_MISSING);
                return false;
            }

            return true;
        }

        private void ClearContainer()
        {
            for (int lI = mapContainer.childCount - 1; lI >= 0; lI--)
                DestroyImmediate(mapContainer.GetChild(lI).gameObject);
        }

        private bool CanSave()
        {
            if (mapContainer == null)
            {
                Debug.LogWarning(WARNING_CONTAINER_MISSING);
                return false;
            }

            if (string.IsNullOrEmpty(levelName))
            {
                Debug.LogWarning(WARNING_LEVEL_NAME_EMPTY);
                return false;
            }

            return true;
        }

        private LevelData BuildLevelData()
        {
            LevelData lLevelData = new LevelData();
            lLevelData.levelName = levelName;
            lLevelData.levelID = levelID;
            lLevelData.cameraDistance = cameraDistance;

            foreach (BlockBehavior lBlock in mapContainer.GetComponentsInChildren<BlockBehavior>())
            {
                if (lBlock is Block)
                    continue;

                lLevelData.blocks.Add(CreateBlockData(lBlock));
            }

            return lLevelData;
        }

        private BlockData CreateBlockData(BlockBehavior pBlock)
        {
            BlockData lBlockData = new BlockData();
            lBlockData.prefabName = pBlock.GetType().Name;
            lBlockData.gridPosition = pBlock.GridPosition;
            lBlockData.category = pBlock.Category;

            if (pBlock is IColorable lColorable)
                lBlockData.color = lColorable.BlockColor;

            if (pBlock is IRotatable lRotatable)
                lBlockData.direction = lRotatable.CurrentDirection;

            if (pBlock is ISpawnable lSpawnable)
            {
                lBlockData.startTick = lSpawnable.StartTick;
                lBlockData.tickDelay = lSpawnable.TicksBetweenSpawn;
                lBlockData.cubeSpawn = lSpawnable.CubeSpawn;
            }

            return lBlockData;
        }
    }
}
