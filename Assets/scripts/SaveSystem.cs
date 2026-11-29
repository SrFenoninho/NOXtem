using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static bool loadSaveOnStart = false;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public static void SaveProgress()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        if (string.IsNullOrEmpty(currentScene) || currentScene == "MainMenu") return;

        PlayerPrefs.SetString("SavedScene", currentScene);

        PlayerKeys playerKeys = Object.FindFirstObjectByType<PlayerKeys>();
        if (playerKeys != null)
        {
            string joinedKeys = string.Join(",", playerKeys.GetKeys());
            PlayerPrefs.SetString("PlayerKeys", joinedKeys);
        }

        PlayerPrefs.Save();
    }

    public static void ApplySaveToPlayer(GameObject player)
    {
        loadSaveOnStart = false;
    }

    public static void LimparSaveProgresso()
    {
        loadSaveOnStart = false;
        PlayerPrefs.DeleteKey("SavedScene");
        PlayerPrefs.DeleteKey("PlayerKeys");
        PlayerPrefs.Save();

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.ClearInventory();
    }
}
