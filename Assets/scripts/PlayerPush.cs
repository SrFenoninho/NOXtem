using UnityEngine;

public class PlayerPush : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public float pushForce = 5f;




    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.moveDirection.y < -0.3f) return;

        Rigidbody rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
        if (pushDir.sqrMagnitude > 0.0001f)
            rb.AddForce(pushDir.normalized * pushForce, ForceMode.Impulse);
    }
}
