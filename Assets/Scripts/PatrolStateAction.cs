using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Patrol State", story: "Patrol along waypoints", category: "Action/FSM", id: "patrol_state_action")]
public partial class PatrolStateAction : Action
{
    private BlackboardVariable<PatrolBotState> stateVar;
    private BlackboardVariable<NavMeshAgent> agentVar;
    private BlackboardVariable<Animator> animatorVar;
    private BlackboardVariable<List<GameObject>> waypointsVar;
    private BlackboardVariable<int> indexVar;
    private BlackboardVariable<float> rotationSpeedVar;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("NavMeshAgent", out agentVar);
        graphAgent.GetVariable("Animator", out animatorVar);
        graphAgent.GetVariable("Waypoints", out waypointsVar);
        graphAgent.GetVariable("CurrentWaypointIndex", out indexVar);
        graphAgent.GetVariable("RotationSpeed", out rotationSpeedVar);

        if (waypointsVar.Value == null || waypointsVar.Value.Count == 0)
            return Status.Failure;

        agentVar.Value.isStopped = false;
        agentVar.Value.SetDestination(waypointsVar.Value[indexVar.Value].transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        NavMeshAgent agent = agentVar.Value;
        Animator animator = animatorVar.Value;
        List<GameObject> waypoints = waypointsVar.Value;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            if (indexVar.Value >= waypoints.Count - 1)
            {
                indexVar.Value = 0;
                animator.SetFloat("Speed", 0f);
                agent.isStopped = true;
                stateVar.Value = PatrolBotState.Wait;
                return Status.Success;
            }

            indexVar.Value++;
            agent.SetDestination(waypoints[indexVar.Value].transform.position);
        }

        if (agent.desiredVelocity != Vector3.zero)
        {
            float speed = Vector3.Project(agent.desiredVelocity, GameObject.transform.forward).magnitude;
            animator.SetFloat("Speed", speed);

            Quaternion lookRotation = Quaternion.LookRotation(agent.desiredVelocity.normalized);
            GameObject.transform.rotation = Quaternion.Slerp(
                GameObject.transform.rotation,
                lookRotation,
                Time.deltaTime * rotationSpeedVar.Value
            );
        }
        else
        {
            animator.SetFloat("Speed", 0f);
        }

        return Status.Running;
    }
}