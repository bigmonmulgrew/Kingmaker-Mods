using UnityEngine;
using UnityModManagerNet;

namespace HelloKingmaker
{
    public static class Main
    {
        private static int clickCount = 0;
        private static HelloMessage message;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            modEntry.Logger.Log("Hello World! Kingmaker mod loaded.");

            modEntry.OnGUI = OnGUI;

            var gameObject = new GameObject("HelloKingmaker");

            Object.DontDestroyOnLoad(gameObject);

            message = gameObject.AddComponent<HelloMessage>();

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.Label("Hello World from the Stolen Lands!");

            if (GUILayout.Button("Say Hello"))
            {
                clickCount++;

                modEntry.Logger.Log($"Screem Size Detected as: {Screen.width}x{Screen.height}.");
                modEntry.Logger.Log($"Hello World! Button pressed {clickCount} times.");
                message.Show();
            }

            GUILayout.Label($"Button presses: {clickCount}");
        }
    }
}