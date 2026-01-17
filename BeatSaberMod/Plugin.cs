using IPA;
using IPA.Config;
using IPA.Utilities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMSGEditorMod
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    public class Plugin
    {
        internal static Plugin Instance { get; private set; }
        internal static string Name => "BMSG Editor Mod";
        private IPA.Logging.Logger logger;

        [Init]
        public void Init(IPA.Logging.Logger logger)
        {
            Instance = this;
            this.logger = logger;
            logger.Info("BMSG Editor Mod initialized");
        }

        [OnStart]
        public void OnApplicationStart()
        {
            logger?.Info("Beat Saber started - applying BMSG Editor Mod");
            SceneManager.sceneLoaded += OnSceneLoaded;
            
            // Immediately try to add button if main menu is already loaded
            Scene mainMenuScene = SceneManager.GetSceneByName("MainMenu");
            if (mainMenuScene.isLoaded)
            {
                logger?.Info("MainMenu already loaded, adding button...");
                InvokeAddButton();
            }
        }

        [OnExit]
        public void OnApplicationQuit()
        {
            logger?.Info("BMSG Editor Mod unloading");
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode sceneMode)
        {
            if (scene.name == "MainMenu")
            {
                logger?.Info($"MainMenu scene loaded: {scene.name}");
                InvokeAddButton();
            }
        }

        private void InvokeAddButton()
        {
            try
            {
                GameObject controllerObj = new GameObject("BMSGEditorController");
                MainMenuController controller = controllerObj.AddComponent<MainMenuController>();
                UnityEngine.Object.DontDestroyOnLoad(controllerObj);
                controller.AddBMSGButton();
            }
            catch (Exception ex)
            {
                logger?.Error($"Failed to add button: {ex.Message}\n{ex.StackTrace}");
            }
        }

        public static void LaunchEditor()
        {
            try
            {
                string editorPath = Path.Combine(Path.GetDirectoryName(Application.persistentDataPath), "BMSGEditor.exe");
                
                if (File.Exists(editorPath))
                {
                    Process.Start(editorPath);
                }
                else
                {
                    Debug.LogError($"BMSG Editor not found at {editorPath}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to launch BMSG Editor: {ex.Message}");
            }
        }
    }
}
