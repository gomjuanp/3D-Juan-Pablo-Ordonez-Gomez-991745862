using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Steering Seek State", story: "Seek random point within bounds", category: "Action/FSM", id: "steering_seek_state_action")]
public partial class SteeringSeekStateAction : Action
{
    private BlackboardVariable<SteeringBotState> stateVar;
    private BlackboardVariable<float> seekRadiusVar;
    private BlackboardVariable<float> arrivalThresholdVar;

    private WanderSteeringBehaviour wanderBehaviour;
    private SeekSteeringBehaviour seekBehaviour;
    private Vector3 targetPoint;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("SeekBoundsRadius", out seekRadiusVar);
        graphAgent.GetVariable("ArrivalThreshold", out arrivalThresholdVar);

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

        Vector3 origin = steeringAgent != null ? steeringAgent.spawnOrigin : Vector3.zero;
        Vector2 randomCircle = Random.insideUnitCircle * seekRadiusVar.Value;
        targetPoint = new Vector3(origin.x + randomCircle.x, GameObject.transform.position.y, origin.z + randomCircle.y);

        seekBehaviour.target = targetPoint;
        wanderBehaviour.enabled = false;
        seekBehaviour.enabled = true;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 currentFlat = new Vector3(GameObject.transform.position.x, 0f, GameObject.transform.position.z);
        Vector3 targetFlat = new Vector3(targetPoint.x, 0f, targetPoint.z);

        if (Vector3.Distance(currentFlat, targetFlat) <= arrivalThresholdVar.Value)
        {
            stateVar.Value = SteeringBotState.Wander;
            return Status.Success;
        }

        return Status.Running;
    }
}