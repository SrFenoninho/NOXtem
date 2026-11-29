using UnityEngine;
using UnityEngine.AI;

public class BossMovement : MonoBehaviour
{



    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    public float walkSpeed = 3.5f;
    public float runSpeed = 7f;
    public float chargeSpeed = 16f;

    [UnityEngine.Serialization.FormerlySerializedAs("pontosTaticos")]
    public System.Collections.Generic.List<Vector3> tacticalPoints = new System.Collections.Generic.List<Vector3>();

    public NavMeshAgent agent { get; private set; }





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private BossController boss;
    private bool manualRotationControl = true;

    private Vector3 lastCheckedPosition;
    private bool hasLastCheckedPosition = false;
    private float stuckTimer = 0f;
    private float sampleInterval = 0.2f;
    private float sampleTimer = 0f;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Update()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh && !agent.isStopped && manualRotationControl)
        {
            if (agent.velocity.sqrMagnitude > 0.15f)
            {
                Vector3 moveDir = agent.velocity;
                moveDir.y = 0f;
                if (moveDir.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(moveDir.normalized);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 7.5f * Time.deltaTime);
                }
            }
        }
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void Initialize(BossController controller)
    {
        boss = controller;
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.speed = walkSpeed;
            agent.acceleration = 30f;
            agent.stoppingDistance = 0.5f;
            agent.autoBraking = true;
            agent.updateRotation = false;

            if (!agent.isOnNavMesh)
            {
                NavMeshHit hit;
                if (NavMesh.SamplePosition(transform.position, out hit, 15.0f, NavMesh.AllAreas))
                {
                    transform.position = hit.position;
                    agent.Warp(hit.position);
                }
            }
        }

        lastCheckedPosition = transform.position;
        hasLastCheckedPosition = true;
        GenerateTacticalPoints();
    }

    public void MoveTo(Vector3 targetPosition, float speed)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;
        agent.isStopped = false;
        agent.speed = speed;
        agent.SetDestination(targetPosition);
        UpdateAnimatorSpeed();
    }

    public void FleeFrom(Vector3 threatPosition, float speed, float distance)
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;

        Vector3 dirAway = transform.position - threatPosition;
        dirAway.y = 0f;
        if (dirAway.sqrMagnitude > 0.0001f)
            dirAway.Normalize();
        else
            dirAway = -transform.forward;

        float[] angles = { 0f, 30f, -30f, 60f, -60f, 90f, -90f, 180f };
        foreach (float angle in angles)
        {
            Vector3 testDir = Quaternion.Euler(0, angle, 0) * dirAway;
            Vector3 targetPoint = transform.position + testDir * distance;

            NavMeshHit hit;
            if (agent.Raycast(targetPoint, out hit))
            {
                float distToWall = hit.distance;

                if (distToWall > 3.5f)
                {
                    Vector3 safeTarget = hit.position - testDir * 1.7f;

                    NavMeshHit sampleHit;
                    if (NavMesh.SamplePosition(safeTarget, out sampleHit, 3f, NavMesh.AllAreas))
                    {
                        agent.isStopped = false;
                        agent.speed = speed;
                        agent.SetDestination(sampleHit.position);
                        UpdateAnimatorSpeed();
                        return;
                    }
                }
                continue;
            }
            else
            {
                agent.isStopped = false;
                agent.speed = speed;
                agent.SetDestination(targetPoint);
                UpdateAnimatorSpeed();
                return;
            }
        }

        StopMovement();
    }

    public bool IsStuck()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh || agent.isStopped || !agent.hasPath)
        {
            stuckTimer = 0f;
            sampleTimer = 0f;
            lastCheckedPosition = transform.position;
            hasLastCheckedPosition = true;
            return false;
        }

        if (!hasLastCheckedPosition)
        {
            lastCheckedPosition = transform.position;
            hasLastCheckedPosition = true;
        }

        sampleTimer += Time.deltaTime;
        if (sampleTimer >= sampleInterval)
        {
            sampleTimer = 0f;

            float distanceMoved = Vector3.Distance(transform.position, lastCheckedPosition);
            lastCheckedPosition = transform.position;

            if (agent.desiredVelocity.magnitude > 0.8f && distanceMoved < 0.15f && agent.remainingDistance > 1.0f)
            {
                stuckTimer += sampleInterval;
                if (stuckTimer >= 0.4f)
                {
                    stuckTimer = 0f;
                    return true;
                }
            }
            else
            {
                stuckTimer = 0f;
            }
        }
        return false;
    }

    public void StopMovement()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            if (agent.hasPath) agent.ResetPath();
        }
        if (boss != null && boss.anim != null) boss.anim.SetFloat("Speed", 0f);
    }

    public void SetRotationUpdate(bool state)
    {
        if (agent != null) agent.updateRotation = false;
        manualRotationControl = state;
    }

    public void LookAt(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(dir.normalized);
    }

    public void UpdateAnimatorSpeed()
    {
        if (boss == null || boss.anim == null) return;
        if (agent != null && agent.enabled && agent.isOnNavMesh && !agent.isStopped)
            boss.anim.SetFloat("Speed", agent.velocity.magnitude);
        else
            boss.anim.SetFloat("Speed", 0f);
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    // Samples random NavMesh positions within the combat zone, keeping only points that
    // are far enough from walls and from each other. Falls back to a looser sampling if
    // fewer than 15 valid points are found on the first pass.
    private void GenerateTacticalPoints()
    {
        tacticalPoints.Clear();
        Vector3 centre = transform.position;
        int attempts = 450;

        CombatZone combatZoneObj = FindFirstObjectByType<CombatZone>();
        if (combatZoneObj == null)
        {
            CombatZone[] allZones = Resources.FindObjectsOfTypeAll<CombatZone>();
            if (allZones != null && allZones.Length > 0)
            {
                foreach (var cz in allZones)
                {
                    if (cz.gameObject.scene.isLoaded)
                    {
                        combatZoneObj = cz;
                        break;
                    }
                }
            }
        }

        Collider zoneCollider = null;
        if (combatZoneObj != null)
            zoneCollider = combatZoneObj.GetComponentInChildren<Collider>();

        for (int i = 0; i < attempts; i++)
        {
            Vector3 candidate = centre + Random.insideUnitSphere * 25f;
            candidate.y = centre.y;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, 10f, NavMesh.AllAreas))
            {
                bool validPoint = true;

                if (zoneCollider != null)
                {
                    try
                    {
                        Vector3 closestSelf = zoneCollider.ClosestPoint(hit.position);
                        if (Vector3.Distance(hit.position, closestSelf) > 0.08f)
                        {
                            validPoint = false;
                        }
                        else
                        {
                            bool tooCloseToWall = false;
                            Vector3[] edgeTests = {
                                hit.position + Vector3.forward * 1.7f,
                                hit.position + Vector3.back * 1.7f,
                                hit.position + Vector3.left * 1.7f,
                                hit.position + Vector3.right * 1.7f
                            };

                            foreach (Vector3 testPoint in edgeTests)
                            {
                                Vector3 closestEdge = zoneCollider.ClosestPoint(testPoint);
                                if (Vector3.Distance(testPoint, closestEdge) > 0.08f)
                                {
                                    tooCloseToWall = true;
                                    break;
                                }
                            }

                            if (tooCloseToWall)
                                validPoint = false;
                        }
                    }
                    catch (System.Exception)
                    {
                        zoneCollider = null;
                    }
                }

                if (!validPoint) continue;

                NavMeshHit edgeHit;
                if (NavMesh.FindClosestEdge(hit.position, out edgeHit, NavMesh.AllAreas))
                {
                    if (edgeHit.distance >= 1.8f)
                    {
                        bool tooClose = false;
                        foreach (Vector3 p in tacticalPoints)
                        {
                            if (Vector3.Distance(p, hit.position) < 2.0f)
                            {
                                tooClose = true;
                                break;
                            }
                        }

                        if (!tooClose)
                            tacticalPoints.Add(hit.position);
                    }
                }
            }

            if (tacticalPoints.Count >= 70) break;
        }

        // Fallback: looser sampling if the first pass yielded too few points.
        if (tacticalPoints.Count < 15)
        {
            tacticalPoints.Clear();
            for (int i = 0; i < 200; i++)
            {
                Vector3 candidate = centre + Random.insideUnitSphere * 25f;
                candidate.y = centre.y;

                NavMeshHit hit;
                if (NavMesh.SamplePosition(candidate, out hit, 12f, NavMesh.AllAreas))
                {
                    NavMeshHit edgeHit;
                    if (NavMesh.FindClosestEdge(hit.position, out edgeHit, NavMesh.AllAreas))
                    {
                        if (edgeHit.distance >= 1.7f)
                        {
                            bool tooClose = false;
                            foreach (Vector3 p in tacticalPoints)
                            {
                                if (Vector3.Distance(p, hit.position) < 2.0f)
                                {
                                    tooClose = true;
                                    break;
                                }
                            }
                            if (!tooClose) tacticalPoints.Add(hit.position);
                        }
                    }
                }
                if (tacticalPoints.Count >= 50) break;
            }
        }
    }
}
