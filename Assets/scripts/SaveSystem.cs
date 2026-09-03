using UnityEngine;
using UnityEngine.SceneManagement;

public static class SaveSystem
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [UnityEngine.Serialization.FormerlySerializedAs("carregarSaveAoIniciar")]
    public static bool loadSaveOnStart = false;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public static void SaveProgress()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("SavedScene", currentScene);
        PlayerPrefs.Save();
    }

    public static void ApplySaveToPlayer(GameObject player)
    {
        loadSaveOnStart = false;
    }

    public static void LimparSaveProgresso()
    {
        PlayerPrefs.DeleteKey("SavedScene");
        PlayerPrefs.DeleteKey("PlayerKeys");
        PlayerPrefs.Save();
    }
}
