using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol Step", story: "Move [NavMeshAgent] along [Waypoints] using [Animator]", category: "Action/BT", id: "patrol_step_bt")]
public partial class PatrolStepAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavMeshAgent;
    [SerializeReference] public BlackboardVariable<Animator> Animator;
    [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
    [SerializeReference] public BlackboardVariable<int> CurrentWaypointIndex;
    [SerializeReference] public BlackboardVariable<float> RotationSpeed;

    protected override Status OnStart()
    {
        NavMeshAgent agent = NavMeshAgent?.Value;
        Animator animator = Animator?.Value;
        List<GameObject> waypoints = Waypoints?.Value;

        if (agent == null || animator == null || waypoints == null || waypoints.Count == 0)
            return Status.Failure;

        if (!agent.isOnNavMesh)
            return Status.Failure;

        agent.isStopped = false;

        float arriveDist = Mathf.Max(agent.stoppingDistance, 0.5f);
        bool needsNewTarget = !agent.pathPending && (
            !agent.hasPath ||
            agent.pathStatus != NavMeshPathStatus.PathComplete ||
            agent.remainingDistance <= arriveDist ||
            agent.desiredVelocity.sqrMagnitude < 0.001f
        );

        if (needsNewTarget)
        {
            // Advance to next valid waypoint on the NavMesh
            for (int attempts = 0; attempts < waypoints.Count; attempts++)
            {
                if (agent.hasPath || attempts > 0)
                {
                    CurrentWaypointIndex.Value = (CurrentWaypointIndex.Value + 1) % waypoints.Count;
                }

                GameObject wp = waypoints[CurrentWaypointIndex.Value];
                if (wp == null) continue;

                Vector3 dest = wp.transform.position;
                if (NavMesh.SamplePosition(dest, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                {
                    dest = hit.position;
                }

                if (agent.SetDestination(dest))
                {
                    break;
                }
            }
        }

        Vector3 desired = agent.desiredVelocity;
        desired.y = 0f;
        if (desired.sqrMagnitude > 0.001f)
        {
            animator.SetFloat("Speed", desired.magnitude);

            Quaternion lookRot = Quaternion.LookRotation(desired.normalized);
            GameObject.transform.rotation = Quaternion.Slerp(
                GameObject.transform.rotation, lookRot, Time.deltaTime * RotationSpeed.Value);
        }
        else
        {
            animator.SetFloat("Speed", 0f);
        }

        // Return Success immediately (as in the Decision Trees slides) so Try In Order re-checks CanSeePlayer next tick
        return Status.Success;
    }
}