using System;
using System.Collections.Generic;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NPC2 Patrol State", story: "Patrol waypoints, watch for player, get tired after 5 waypoints", category: "Action/FSM", id: "npc2_patrol_state")]
public partial class Npc2PatrolStateAction : Action
{
    private BlackboardVariable<NPC2State> stateVar;
    private BlackboardVariable<NavMeshAgent> agentVar;
    private BlackboardVariable<Animator> animatorVar;
    private BlackboardVariable<List<GameObject>> waypointsVar;
    private BlackboardVariable<int> indexVar;
    private BlackboardVariable<int> visitedVar;
    private BlackboardVariable<GameObject> playerVar;
    private BlackboardVariable<float> visionRangeVar;
    private BlackboardVariable<float> rotationSpeedVar;
    private bool hasCheeredForSighting = false;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("NavMeshAgent", out agentVar);
        graphAgent.GetVariable("Animator", out animatorVar);
        graphAgent.GetVariable("Waypoints", out waypointsVar);
        graphAgent.GetVariable("CurrentWaypointIndex", out indexVar);
        graphAgent.GetVariable("WaypointsVisited", out visitedVar);
        graphAgent.GetVariable("Player", out playerVar);
        graphAgent.GetVariable("VisionRange", out visionRangeVar);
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

        // 1. Check 90-degree vision cone for Main Player
        bool canSeePlayer = playerVar.Value != null &&
            VisionHelper.CanSeeTarget(GameObject.transform, playerVar.Value.transform, visionRangeVar.Value, 90f);

        if (canSeePlayer)
        {
            if (!hasCheeredForSighting)
            {
                hasCheeredForSighting = true;
                agent.isStopped = true;
                animator.SetFloat("Speed", 0f);
                stateVar.Value = NPC2State.Cheering;
                return Status.Success;
            }
        }
        else
        {
            hasCheeredForSighting = false;
        }

        // 2. Check waypoint arrival & tired threshold (5 waypoints)
        if (agent.hasPath && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            visitedVar.Value++;
            indexVar.Value = (indexVar.Value + 1) % waypointsVar.Value.Count;

            if (visitedVar.Value >= 5)
            {
                visitedVar.Value = 0;
                agent.isStopped = true;
                animator.SetFloat("Speed", 0f);
                stateVar.Value = NPC2State.Tired;
                return Status.Success;
            }

            agent.SetDestination(waypointsVar.Value[indexVar.Value].transform.position);
        }

        // 3. Root Motion speed & rotation
        if (agent.desiredVelocity != Vector3.zero)
        {
            float speed = Vector3.Project(agent.desiredVelocity, GameObject.transform.forward).magnitude;
            animator.SetFloat("Speed", speed);

            Quaternion lookRot = Quaternion.LookRotation(agent.desiredVelocity.normalized);
            GameObject.transform.rotation = Quaternion.Slerp(
                GameObject.transform.rotation, lookRot, Time.deltaTime * rotationSpeedVar.Value);
        }
        else
        {
            animator.SetFloat("Speed", 0f);
        }

        return Status.Running;
    }
}