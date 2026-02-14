using HarmonyLib;

using TMPro;

namespace UnlocksSearch;

[HarmonyPatch(typeof(TMP_InputField), nameof(TMP_InputField.OnEnable))]
internal class Patches
{
    [HarmonyPostfix]
    public static void TMP_InputField_OnEnable_Postfix(TMP_InputField __instance)
    {
        if (__instance.gameObject.name != Constants.INPUT_FIELD_NAME)
            return;

        UnlocksSearch.Logger.LogDebug("TMP_InputField.OnEnable called for search input field. Setting placeholder text.");
        __instance.text = string.Empty;

        var placeholder = __instance.placeholder as TextMeshProUGUI;
        if (placeholder != null)
            placeholder.text = Constants.INPUT_FIELD_PLACEHOLDER_TEXT;

        if (__instance.gameObject.activeSelf)
        {
            __instance.SendOnSubmit();
        }
    }
}

[HarmonyPatch(typeof(MyButtonTabs), nameof(MyButtonTabs.Select))]
internal class MyButtonTabs_Select_Patch
{
    [HarmonyPostfix]
    public static void MyButtonTabs_Select_Postfix(MyButtonTabs __instance)
    {
        if (__instance == null || __instance.WasCollected)
            return;

        if (__instance.gameObject == null || __instance.gameObject.WasCollected)
            return;

        var activeWindow = WindowManager.activeWindow;
        if (activeWindow.gameObject.name != "W_Unlocks")
            return;

        UnlocksSearch.Logger.LogDebug($"MyButtonTabs.Select called for tab: {__instance.gameObject.name}");
        
        var searchInput = activeWindow.transform.Find("Header/Header/UnlocksSearchInput")?.GetComponent<TMP_InputField>();
        if (__instance.gameObject.name != "B_Items")
        {
            searchInput?.gameObject?.SetActive(false);
            return;
        }

        UnlocksSearch.Logger.LogDebug("B_Items tab selected. Activating search input field.");
        searchInput?.gameObject?.SetActive(true);
    }
}