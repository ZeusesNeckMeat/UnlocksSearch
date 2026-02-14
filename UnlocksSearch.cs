using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

using HarmonyLib;

using System;
using System.Linq;

using UnityEngine.SceneManagement;

namespace UnlocksSearch;

[BepInPlugin(Constants.GUID, Constants.MODNAME, Constants.VERSION)]
public class UnlocksSearch : BasePlugin
{
    private const string _OBJECT_NAME_UI = "UI";
    private const string _UNLOCKS_TRANSFORM_PATH = "Tabs/W_Unlocks";

    private static ManualLogSource _logger;
    public static ManualLogSource Logger => _logger;

    public UnlocksSearch()
    {
        _logger = Log;
    }

    public override void Load()
    {
        var harmony = new Harmony(Constants.GUID);
        harmony.PatchAll();
        SceneManager.sceneLoaded += new Action<Scene, LoadSceneMode>(SceneManager_sceneLoaded);
    }

    private void SceneManager_sceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _logger.LogInfo($"Scene loaded: {scene.name}");

        if (scene.name != "MainMenu")
            return;

        var rootGameObjects = scene.GetRootGameObjects();
        if (rootGameObjects == null || rootGameObjects.Count == 0)
        {
            _logger.LogError("Failed to get root game objects.");
            return;
        }

        var uiRoot = rootGameObjects.FirstOrDefault(obj => string.Equals(obj.name, _OBJECT_NAME_UI, StringComparison.OrdinalIgnoreCase));
        if (uiRoot == null)
        {
            _logger.LogError($"Failed to find root game object with name '{_OBJECT_NAME_UI}'.");
            return;
        }

        var unlocksTransform = uiRoot.transform.Find(_UNLOCKS_TRANSFORM_PATH);
        if (!unlocksTransform)
        {
            _logger.LogError($"Failed to find transform at path '{_UNLOCKS_TRANSFORM_PATH}' under '{_OBJECT_NAME_UI}'.");
            return;
        }

        SearchInputFactory.CreateSearchInput(unlocksTransform);
    }
}