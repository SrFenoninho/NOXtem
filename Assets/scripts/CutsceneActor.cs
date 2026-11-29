using UnityEngine;
using System.Collections;

[System.Serializable]
public class CutsceneKeyframe
{
    public Transform targetTransform;
    public float duration = 2f;
    public string animTrigger;
}

public class CutsceneActor : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("Actor Settings")]
    public float delayInicial = 0f;
    public Animator atorAnimator;

    [Header("Script")]
    public CutsceneKeyframe[] rotina;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Coroutine activeRoutine;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void IniciarAcao()
    {
        if (activeRoutine != null)
            StopCoroutine(activeRoutine);

        activeRoutine = StartCoroutine(ExecutarRotina());
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private IEnumerator ExecutarRotina()
    {
        if (rotina == null || rotina.Length == 0)
        {
            activeRoutine = null;
            yield break;
        }

        if (delayInicial > 0f)
            yield return new WaitForSeconds(delayInicial);

        foreach (CutsceneKeyframe passo in rotina)
        {
            if (passo == null) continue;

            if (atorAnimator != null && !string.IsNullOrEmpty(passo.animTrigger))
                atorAnimator.SetTrigger(passo.animTrigger);

            if (passo.targetTransform != null)
            {
                Vector3 posInicial = transform.position;
                Quaternion rotInicial = transform.rotation;

                if (passo.duration > 0f)
                {
                    float passado = 0f;
                    while (passado < passo.duration)
                    {
                        if (passo.targetTransform == null) break;
                        passado += Time.deltaTime;
                        float progresso = Mathf.Clamp01(passado / passo.duration);

                        transform.position = Vector3.Lerp(posInicial, passo.targetTransform.position, progresso);
                        transform.rotation = Quaternion.Slerp(rotInicial, passo.targetTransform.rotation, progresso);

                        yield return null;
                    }
                }

                if (passo.targetTransform != null)
                {
                    transform.position = passo.targetTransform.position;
                    transform.rotation = passo.targetTransform.rotation;
                }
            }
            else if (passo.duration > 0f)
            {
                yield return new WaitForSeconds(passo.duration);
            }
        }

        activeRoutine = null;
    }
}
