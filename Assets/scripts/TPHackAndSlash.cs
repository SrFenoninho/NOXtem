using UnityEngine;

public class TPHackAndSlash : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public string sceneToLoad;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private bool triggered = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void OnTriggerEnter(Collider other)
    {
        if (triggered || !other.CompareTag("Player") || string.IsNullOrEmpty(sceneToLoad)) return;

        triggered = true;
        LoadingManager.Carregar(sceneToLoad);
    }
}
