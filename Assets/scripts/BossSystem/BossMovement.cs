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


    public NavMeshAgent agent { get; private set; }




    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private BossController boss;


    [UnityEngine.Serialization.FormerlySerializedAs("pontosTaticos")]
    public System.Collections.Generic.List<Vector3> tacticalPoints = new System.Collections.Generic.List<Vector3>();
    private bool manualRotationControl = true;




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

        GenerateTacticalPoints();
    }





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Update()
    {
        if (agent != null && agent.enabled && !agent.isStopped && manualRotationControl)
        {
            if (agent.velocity.sqrMagnitude > 0.15f)
            {
                Vector3 moveDir = agent.velocity.normalized;
                moveDir.y = 0;
                if (moveDir != Vector3.zero)
                {
                    Quaternion targetRot = Quaternion.LookRotation(moveDir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 7.5f * Time.deltaTime);
                }
            }

            AvoidWallsProactively();
        }
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    private void AvoidWallsProactively()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh || !agent.hasPath) return;

        Vector3 moveDir = agent.velocity.normalized;
        if (moveDir == Vector3.zero) moveDir = transform.forward;

        int obstacleMask = ~LayerMask.GetMask("Player", "Ignore Raycast");

        RaycastHit physHit;
        Vector3 rayStart = transform.position + Vector3.up * 1.0f + moveDir * 0.8f;
        float rayRange = 2.0f;

        if (Physics.Raycast(rayStart, moveDir, out physHit, rayRange, obstacleMask))
        {
            if (physHit.collider.isTrigger)
            {
                Debug.DrawLine(rayStart, rayStart + moveDir * rayRange, Color.green);
                return;
            }

            Debug.DrawLine(rayStart, physHit.point, Color.red);

            Vector3 wallNormal = physHit.normal;
            wallNormal.y = 0;

            Debug.DrawRay(physHit.point, wallNormal * 2.0f, Color.blue);

            Vector3 steeringAvoid = (moveDir + wallNormal * 1.6f).normalized;
            Vector3 targetAvoidPoint = transform.position + steeringAvoid * 3.5f;

            Debug.DrawLine(transform.position, targetAvoidPoint, Color.yellow);

            NavMeshHit navHit;
            if (NavMesh.SamplePosition(targetAvoidPoint, out navHit, 4f, NavMesh.AllAreas))
                agent.SetDestination(navHit.position);
        }
        else
        {
            Debug.DrawLine(rayStart, rayStart + moveDir * rayRange, Color.green);
        }
    }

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

        Vector3 dirAway = (transform.position - threatPosition).normalized;
        dirAway.y = 0;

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

    private Vector3 lastCheckedPosition;
    private float stuckTimer = 0f;
    private float sampleInterval = 0.2f;
    private float sampleTimer = 0f;

    public bool IsStuck()
    {
        if (agent == null || !agent.enabled || !agent.isOnNavMesh || agent.isStopped || !agent.hasPath)
        {
            stuckTimer = 0f;
            sampleTimer = 0f;
            return false;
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
        if (boss.anim != null) boss.anim.SetFloat("Speed", 0f);
    }

    public void SetRotationUpdate(bool state)
    {
        if (agent != null) agent.updateRotation = state;
        manualRotationControl = state;
    }

    public void LookAt(Vector3 target)
    {
        Vector3 dir = (target - transform.position).normalized;
        dir.y = 0;
        if(dir != Vector3.zero) transform.rotation = Quaternion.LookRotation(dir);
    }

    public void UpdateAnimatorSpeed()
    {
        if (boss.anim == null) return;
        if (agent != null && agent.enabled && !agent.isStopped)
            boss.anim.SetFloat("Speed", agent.velocity.magnitude);
        else
            boss.anim.SetFloat("Speed", 0f);
    }
}
