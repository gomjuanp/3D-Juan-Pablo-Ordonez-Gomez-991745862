using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Steering Wander State", story: "Wander until too far from origin", category: "Action/FSM", id: "steering_wander_state_action")]
public partial class SteeringWanderStateAction : Action
{
    private BlackboardVariable<SteeringBotState> stateVar;
    private BlackboardVariable<float> maxDistanceVar;

    private WanderSteeringBehaviour wanderBehaviour;
    private SeekSteeringBehaviour seekBehaviour;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("MaxDistanceFromOrigin", out maxDistanceVar);

        wanderBehaviour = GameObject.GetComponent<WanderSteeringBehaviour>();
        seekBehaviour = null;
        foreach (SeekSteeringBehaviour behaviour in GameObject.GetComponents<SeekSteeringBehaviour>())
        {
            if (behaviour.GetType() == typeof(SeekSteeringBehaviour))
            {
                seekBehaviour = behaviour;
                break;
            }
        }

        if (wanderBehaviour == null || seekBehaviour == null)
            return Status.Failure;

        SteeringAgent steeringAgent = GameObject.GetComponent<SteeringAgent>();
        if (steeringAgent != null)
            steeringAgent.reachedGoal = false;

        wanderBehaviour.enabled = true;
        seekBehaviour.enabled = false;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 flatPos = new Vector3(GameObject.transform.position.x, 0f, GameObject.transform.position.z);
        if (flatPos.magnitude > maxDistanceVar.Value)
        {
            stateVar.Value = SteeringBotState.Seek;
            return Status.Success;
        }

        return Status.Running;
    }
}