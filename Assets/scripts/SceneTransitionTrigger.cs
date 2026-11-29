using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionTrigger : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Scene Transition Settings")]
    [Tooltip("Exact scene name (e.g. Level2)")]
    public string sceneName;

    [Tooltip("Tick this to use the Build Index instead of the scene name")]
    public bool useBuildIndex = false;
    public int sceneBuildIndex;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool triggered = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag("Player")) return;

        if (useBuildIndex)
        {
            if (sceneBuildIndex < 0 || sceneBuildIndex >= SceneManager.sceneCountInBuildSettings) return;
        }
        else if (string.IsNullOrEmpty(sceneName))
        {
            return;
        }

        triggered = true;

        PlayerKeys keys = other.GetComponentInParent<PlayerKeys>();
        if (keys != null)
        {
            string joinedKeys = string.Join(",", keys.GetKeys());
            PlayerPrefs.SetString("PlayerKeys", joinedKeys);
            PlayerPrefs.Save();
        }

        if (useBuildIndex)
            LoadingManager.Carregar(sceneBuildIndex);
        else
            LoadingManager.Carregar(sceneName);
    }
}
