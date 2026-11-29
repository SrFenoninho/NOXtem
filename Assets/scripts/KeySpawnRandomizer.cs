using System.Collections.Generic;
using UnityEngine;

public class KeySpawnRandomizer : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Key Spawn Points")]
    public GameObject[] keyObjects;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        if (keyObjects == null || keyObjects.Length == 0) return;

        List<GameObject> validKeys = new List<GameObject>();
        for (int i = 0; i < keyObjects.Length; i++)
        {
            if (keyObjects[i] != null)
                validKeys.Add(keyObjects[i]);
        }

        if (validKeys.Count == 0) return;

        int keepIndex = Random.Range(0, validKeys.Count);

        for (int i = 0; i < validKeys.Count; i++)
        {
            if (i != keepIndex)
                Destroy(validKeys[i]);
        }
    }
}
