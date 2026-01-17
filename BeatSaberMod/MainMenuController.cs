using UnityEngine;
using UnityEngine.UI;
using System;

namespace BMSGEditorMod
{
    public class MainMenuController : MonoBehaviour
    {
        public static MainMenuController Instance { get; private set; }
        private bool hasAddedButton = false;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            AddBMSGButton();
        }

        public void AddBMSGButton()
        {
            if (hasAddedButton)
                return;

            try
            {
                // Find the main menu canvas - try multiple names
                Canvas mainCanvas = null;
                Canvas[] canvases = FindObjectsOfType<Canvas>();

                foreach (Canvas canvas in canvases)
                {
                    if (canvas.name.Contains("MainMenuCanvas") || canvas.name.Contains("MainMenu"))
                    {
                        mainCanvas = canvas;
                        break;
                    }
                }

                if (mainCanvas == null)
                {
                    Debug.LogWarning("Could not find MainMenuCanvas, attempting to find buttons container directly...");
                    // Alternative: find buttons container directly
                    Transform buttonsContainer = FindObjectOfType<Transform>()?.Find("MainMenuCanvas/Buttons");
                    if (buttonsContainer != null)
                    {
                        CreateButton(buttonsContainer);
                        hasAddedButton = true;
                    }
                    return;
                }

                // Find the menu buttons container
                Transform buttonContainerTransform = mainCanvas.transform.Find("Buttons");
                if (buttonContainerTransform == null)
                {
                    buttonContainerTransform = mainCanvas.transform.Find("MainMenuButtons");
                }

                if (buttonContainerTransform == null)
                {
                    Debug.LogWarning("Could not find Buttons container");
                    return;
                }

                CreateButton(buttonContainerTransform);
                hasAddedButton = true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to add BMSG button: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void CreateButton(Transform buttonsContainer)
        {
            try
            {
                // Duplicate an existing button as template
                if (buttonsContainer.childCount == 0)
                {
                    Debug.LogWarning("No buttons found to use as template");
                    return;
                }

                Transform existingButton = buttonsContainer.GetChild(0);
                GameObject newButtonObj = Instantiate(existingButton.gameObject, buttonsContainer);
                newButtonObj.name = "BMSGEditorButton";

                // Setup the button
                Button button = newButtonObj.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(OnBMSGButtonClicked);
                }

                // Update button text
                Text buttonText = newButtonObj.GetComponentInChildren<Text>();
                if (buttonText != null)
                {
                    buttonText.text = "BMSG Editor";
                }

                // Update button layout element if present
                LayoutElement layoutElement = newButtonObj.GetComponent<LayoutElement>();
                if (layoutElement != null)
                {
                    layoutElement.preferredHeight = 8;
                }

                Debug.Log("BMSG Editor button added successfully to main menu");
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to create button: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void OnBMSGButtonClicked()
        {
            Debug.Log("BMSG Editor button clicked");
            Plugin.LaunchEditor();
        }
    }
}
