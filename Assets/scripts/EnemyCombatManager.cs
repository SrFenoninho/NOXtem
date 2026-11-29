using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public static class EnemyCombatManager
{




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    public static int maxSimultaneousAttackers = 2;
    public static float groupCooldownMin = 0.5f;
    public static float groupCooldownMax = 1.2f;

    private static readonly List<EnemyAI> registeredEnemies = new List<EnemyAI>();
    private static readonly List<EnemyAI> currentAttackers = new List<EnemyAI>();
    private static float nextGroupTime = 0f;
    private static bool sceneHookRegistered = false;





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public static void Register(EnemyAI enemy)
    {
        if (enemy == null) return;
        EnsureSceneHook();

        if (!registeredEnemies.Contains(enemy))
            registeredEnemies.Add(enemy);
    }

    public static void Unregister(EnemyAI enemy)
    {
        registeredEnemies.Remove(enemy);
        ReleaseToken(enemy);
    }

    public static bool RequestAttackToken(EnemyAI requester)
    {
        if (requester == null) return false;
        PruneDestroyed();

        if (currentAttackers.Contains(requester)) return false;
        if (currentAttackers.Count >= maxSimultaneousAttackers) return false;
        if (Time.time < nextGroupTime) return false;

        currentAttackers.Add(requester);
        return true;
    }

    public static void ReleaseToken(EnemyAI attacker)
    {
        if (!currentAttackers.Remove(attacker)) return;

        if (currentAttackers.Count == 0)
            nextGroupTime = Time.time + Random.Range(groupCooldownMin, groupCooldownMax);
    }

    public static bool HasToken(EnemyAI enemy) => currentAttackers.Contains(enemy);

    public static int AttackerCount
    {
        get
        {
            PruneDestroyed();
            return currentAttackers.Count;
        }
    }

    public static int EnemyCount
    {
        get
        {
            PruneDestroyed();
            return registeredEnemies.Count;
        }
    }

    public static void Clear()
    {
        registeredEnemies.Clear();
        currentAttackers.Clear();
        nextGroupTime = 0f;
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        Clear();
        sceneHookRegistered = false;
    }

    private static void EnsureSceneHook()
    {
        if (sceneHookRegistered) return;
        sceneHookRegistered = true;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private static void OnSceneUnloaded(Scene scene)
    {
        Clear();
    }

    private static void PruneDestroyed()
    {
        registeredEnemies.RemoveAll(e => e == null);
        currentAttackers.RemoveAll(e => e == null);
    }
}
