using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DarkZone : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public string zoneID = "DarkZone_1";

    [Header("Crouching")]
    public bool forceCrouch = false;

    [Header("Lighting")]
    public bool disableExternalLights = true;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private Transform player;
    private Collider zoneCollider;
    private Lighter lighter;
    private bool playerInZone = false;
    private FPMove fpMove;
    private readonly List<Light> disabledExternalLights = new List<Light>();





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;

        zoneCollider = GetComponent<Collider>();
        if (zoneCollider != null)
            zoneCollider.isTrigger = true;

        lighter = Object.FindFirstObjectByType<Lighter>();
        fpMove = Object.FindFirstObjectByType<FPMove>();
    }

    void Update()
    {
        if (player == null || zoneCollider == null) return;

        Vector3 samplePoint = player.position + Vector3.up * 0.5f;
        bool containsPlayer = (zoneCollider.ClosestPoint(samplePoint) - samplePoint).sqrMagnitude < 0.0001f;

        if (forceCrouch && playerInZone && fpMove != null && !fpMove.isCrouching)
            fpMove.ForceCrouch();

        if (containsPlayer && !playerInZone)
        {
            EnterZone();
        }
        else if (!containsPlayer && playerInZone)
        {
            ExitZone();
        }
    }

    void OnDisable()
    {
        ExitZone();
    }

    void OnDestroy()
    {
        ExitZone();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void EnterZone()
    {
        playerInZone = true;

        if (DarknessManager.Instance != null)
        {
            DarknessManager.Instance.SetInDarkZone(true);
            if (lighter != null)
                lighter.SetZoneValues(DarknessManager.Instance.darkRadius, DarknessManager.Instance.darkSoftness);
        }

        if (forceCrouch && fpMove != null && !fpMove.isCrouching)
            fpMove.ForceCrouch();

        if (disableExternalLights)
            DisableExternalLights();
    }

    private void ExitZone()
    {
        if (!playerInZone) return;

        playerInZone = false;

        RestoreExternalLights();

        if (DarknessManager.Instance != null)
            DarknessManager.Instance.SetInDarkZone(false);

        if (lighter != null && (DarknessManager.Instance == null || !DarknessManager.Instance.IsInDarkZone()))
            lighter.ClearZoneValues();

        if (forceCrouch && fpMove != null)
            fpMove.TryStandUp();
    }

    private void DisableExternalLights()
    {
        disabledExternalLights.Clear();

        Light[] sceneLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        foreach (Light l in sceneLights)
        {
            if (l == null || !l.enabled) continue;
            if (lighter != null && l == lighter.lighterLight) continue;
            if (player != null && l.transform.IsChildOf(player)) continue;
            if (l.transform.IsChildOf(transform)) continue;

            if (zoneCollider != null &&
                (zoneCollider.ClosestPoint(l.transform.position) - l.transform.position).sqrMagnitude < 0.0001f)
                continue;

            l.enabled = false;
            disabledExternalLights.Add(l);
        }
    }

    private void RestoreExternalLights()
    {
        for (int i = 0; i < disabledExternalLights.Count; i++)
        {
            if (disabledExternalLights[i] != null)
                disabledExternalLights[i].enabled = true;
        }
        disabledExternalLights.Clear();
    }
}
