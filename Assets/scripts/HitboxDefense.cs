using UnityEngine;

public class HitboxDefense : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Defense Settings")]

    public GameObject defenseWallPrefab;
    public Transform spawnPoint;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private GameObject currentDefenseWall;
    private bool isDefenseActive = false;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    private void OnDisable()
    {
        DeactivateDefense();
    }

    private void OnDestroy()
    {
        DeactivateDefense();
    }

    private void OnDrawGizmos()
    {
        if (spawnPoint != null)
        {
            Gizmos.color = new Color(0f, 0.6f, 1f, 0.4f);
            Gizmos.matrix = spawnPoint.localToWorldMatrix;

            Gizmos.DrawCube(Vector3.zero, new Vector3(2.6f, 2.0f, 0.4f));

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(2.6f, 2.0f, 0.4f));
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void ActivateDefense()
    {
        if (isDefenseActive) return;

        isDefenseActive = true;

        if (defenseWallPrefab != null && spawnPoint != null && currentDefenseWall == null)
            currentDefenseWall = Instantiate(defenseWallPrefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);

        PlayerHealth ph = GetPlayerHealth();
        if (ph != null) ph.isDefending = true;
    }

    public void DeactivateDefense()
    {
        if (!isDefenseActive && currentDefenseWall == null) return;

        isDefenseActive = false;

        if (currentDefenseWall != null)
        {
            Destroy(currentDefenseWall);
            currentDefenseWall = null;
        }

        PlayerHealth ph = GetPlayerHealth();
        if (ph != null) ph.isDefending = false;
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private PlayerHealth GetPlayerHealth()
    {
        PlayerHealth ph = GetComponentInParent<PlayerHealth>();
        if (ph != null && ph.enabled)
            return ph;

        foreach (PlayerHealth candidate in FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None))
        {
            if (candidate != null && candidate.enabled)
                return candidate;
        }

        return ph;
    }
}
