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

        agent.isStopped = false;

        if (!agent.hasPath || (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance))
        {
            if (agent.hasPath)
            {
                CurrentWaypointIndex.Value = (CurrentWaypointIndex.Value + 1) % waypoints.Count;
            }
            agent.SetDestination(waypoints[CurrentWaypointIndex.Value].transform.position);
        }

        if (agent.desiredVelocity != Vector3.zero)
        {
            float speed = Vector3.Project(agent.desiredVelocity, GameObject.transform.forward).magnitude;
            animator.SetFloat("Speed", speed);

            Quaternion lookRot = Quaternion.LookRotation(agent.desiredVelocity.normalized);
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