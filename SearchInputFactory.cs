using Assets.Scripts.Inventory__Items__Pickups.Items;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TMPro;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnlocksSearch;

internal static class SearchInputFactory
{
    private const string _PARENT_PATH = "Header/Header";
    private const string _REFERENCE_TITLE_PATH = "T_Title";
    private const string _UNLOCK_CONTAINERS_PATH = "WindowLayers/Content/ScrollRect/Content/";
    private static GameObject _inputFieldPrefab;

    public static void CreateSearchInput(Transform unlocksTransform)
    {
        if (_inputFieldPrefab != null && !_inputFieldPrefab.WasCollected)
        {
            UnlocksSearch.Logger.LogInfo("Search input already exists and is valid. Skipping creation.");
            return;
        }

        var parentHeaderTransform = unlocksTransform.Find(_PARENT_PATH);
        if (!parentHeaderTransform)
        {
            UnlocksSearch.Logger.LogError($"Failed to find parent header transform at path '{_PARENT_PATH}' under unlocks transform.");
            return;
        }

        var referenceText = parentHeaderTransform.Find(_REFERENCE_TITLE_PATH)?.GetComponent<TextMeshProUGUI>();
        if (!referenceText)
        {
            UnlocksSearch.Logger.LogInfo($"Failed to find reference text at path '{_REFERENCE_TITLE_PATH}' under unlocks transform.");
        }

        _inputFieldPrefab = new GameObject("UnlocksSearchInput");
        _inputFieldPrefab.transform.SetParent(parentHeaderTransform, false);

        var inputRectTransform = _inputFieldPrefab.AddComponent<RectTransform>();
        inputRectTransform.anchorMin = new Vector2(0.4f, 0.25f);
        inputRectTransform.anchorMax = new Vector2(0.7f, 0.75f);
        inputRectTransform.anchoredPosition = Vector2.zero;
        inputRectTransform.sizeDelta = Vector2.zero;

        var inputImage = _inputFieldPrefab.AddComponent<Image>();
        inputImage.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);
        inputImage.type = Image.Type.Sliced;

        var borderObject = new GameObject("Border");
        borderObject.transform.SetParent(_inputFieldPrefab.transform, false);
        var borderRectTransform = borderObject.AddComponent<RectTransform>();
        borderRectTransform.anchorMin = Vector2.zero;
        borderRectTransform.anchorMax = Vector2.one;
        borderRectTransform.sizeDelta = new Vector2(2, 2);
        borderObject.AddComponent<Image>().color = new Color(0.3f, 0.3f, 0.3f, 0.8f);
        borderObject.transform.SetAsFirstSibling();

        var inputField = _inputFieldPrefab.AddComponent<TMP_InputField>();
        inputField.SetName(Constants.INPUT_FIELD_NAME);
        inputField.textComponent = CreateInputText(_inputFieldPrefab.transform, referenceText);
        inputField.placeholder = CreatePlaceholder(_inputFieldPrefab.transform, referenceText);
        inputField.text = "";
        inputField.characterLimit = 50;

        inputField.onSubmit.AddListener(new Action<string>(input =>
        {
            UnlocksSearch.Logger.LogInfo($"Search input submitted: '{input}'");
            FilterItems(input);
        }));
    }

    private static void FilterItems(string searchTerm)
    {
        searchTerm = searchTerm?.Trim();
        var itemsContent = WindowManager.activeWindow.transform.Find(_UNLOCK_CONTAINERS_PATH);
        var allUnlockContainers = itemsContent.GetComponentsInChildren<UnlockContainer>(true);

        if (string.IsNullOrEmpty(searchTerm))
        {
            for (var i = 0; i < allUnlockContainers.Count; i++)
            {
                var unlockContainer = allUnlockContainers[i];
                if (unlockContainer == null
                    || unlockContainer.WasCollected
                    || unlockContainer.gameObject == null
                    || unlockContainer.gameObject.WasCollected
                    || unlockContainer.unlockable == null
                    || unlockContainer.unlockable.WasCollected)
                    continue;

                unlockContainer.gameObject.SetActive(true);
            }
        }

        var totalMatches = 0;
        var totalDeactivated = 0;
        for (var i = 0; i < allUnlockContainers.Count; i++)
        {
            var unlockContainer = allUnlockContainers[i];
            if (unlockContainer == null
                || unlockContainer.WasCollected
                || unlockContainer.unlockable == null
                || unlockContainer.unlockable.WasCollected)
                continue;

            var itemData = unlockContainer.unlockable.TryCast<ItemData>();
            if (itemData == null)
            {
                UnlocksSearch.Logger.LogDebug($"Unlockable in container '{unlockContainer.gameObject.name}' is not an ItemData. Skipping.");
                continue;
            }

            if ((itemData.GetName()?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) 
                || (itemData.GetShortDescription()?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) 
                || (itemData.GetDescription()?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false))
            {
                unlockContainer.gameObject.SetActive(true);
                totalMatches++;
            }
            else
            {
                unlockContainer.gameObject.SetActive(false);
                totalDeactivated++;
            }
        }

        UnlocksSearch.Logger.LogInfo($"Total item count: {allUnlockContainers.Count} | Total matching search: {totalMatches} | Total Deactivated: {totalDeactivated}");
    }

    private static TextMeshProUGUI CreateInputText(Transform parent, TextMeshProUGUI referenceText)
    {
        var textObj = new GameObject("Text");
        textObj.transform.SetParent(parent, false);

        var textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(0.97f, 1);
        textRect.sizeDelta = Vector2.zero;

        var text = textObj.AddComponent<TextMeshProUGUI>();

        if (referenceText)
        {
            text.font = referenceText.font;
            text.fontSize = 24;
            text.color = referenceText.color;
        }
        else
        {
            text.fontSize = 24;
            text.color = Color.white;
        }

        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.margin = new Vector4(10, 0, 10, 0);

        return text;
    }

    private static TextMeshProUGUI CreatePlaceholder(Transform parent, TextMeshProUGUI referenceText)
    {
        var placeholderObj = new GameObject("Placeholder");
        placeholderObj.transform.SetParent(parent, false);

        var placeholderRect = placeholderObj.AddComponent<RectTransform>();
        placeholderRect.anchorMin = new Vector2(0, 0);
        placeholderRect.anchorMax = new Vector2(0.97f, 1);
        placeholderRect.sizeDelta = Vector2.zero;

        var placeholder = placeholderObj.AddComponent<TextMeshProUGUI>();
        placeholder.text = Constants.INPUT_FIELD_PLACEHOLDER_TEXT;

        if (referenceText)
        {
            placeholder.font = referenceText.font;
            placeholder.fontSize = 24;
        }
        else
        {
            placeholder.fontSize = 24;
        }

        placeholder.alignment = TextAlignmentOptions.MidlineLeft;
        placeholder.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        placeholder.fontStyle = FontStyles.Italic;
        placeholder.margin = new Vector4(10, 0, 10, 0);

        return placeholder;
    }
}