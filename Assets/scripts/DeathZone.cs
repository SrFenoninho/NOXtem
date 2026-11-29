using UnityEngine;

public class DeathZone : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Respawn")]

    public Transform respawnPoint;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Hitbox>() != null) return;

        if (other.CompareTag("Player"))
        {
            CharacterController cc = other.GetComponentInParent<CharacterController>();
            Teleport(cc != null ? cc.gameObject : other.gameObject);
            return;
        }

        EnemyAI enemy = other.GetComponentInParent<EnemyAI>();
        if (enemy != null)
            Teleport(enemy.gameObject);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    void Teleport(GameObject obj)
    {
        if (obj == null || respawnPoint == null) return;

        CharacterController cc = obj.GetComponent<CharacterController>();
        if (cc != null)
        {
            cc.enabled = false;
            obj.transform.position = respawnPoint.position;
            cc.enabled = true;
        }
        else
        {
            obj.transform.position = respawnPoint.position;
        }

        FPMove fpMove = obj.GetComponent<FPMove>();
        if (fpMove != null) fpMove.ResetVelocity();

        TPMove tpMove = obj.GetComponent<TPMove>();
        if (tpMove != null) tpMove.ResetVelocity();

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}
