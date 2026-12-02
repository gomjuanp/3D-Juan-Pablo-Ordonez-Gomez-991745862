using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait State", story: "Wait 5 seconds then return to patrol", category: "Action/FSM", id: "wait_state_action")]
public partial class WaitStateAction : Action
{
    private BlackboardVariable<PatrolBotState> stateVar;
    private BlackboardVariable<NavMeshAgent> agentVar;
    private BlackboardVariable<Animator> animatorVar;
    private BlackboardVariable<float> waitDurationVar;

    private float timer;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("NavMeshAgent", out agentVar);
        graphAgent.GetVariable("Animator", out animatorVar);
        graphAgent.GetVariable("WaitDuration", out waitDurationVar);

        timer = 0f;
        agentVar.Value.isStopped = true;
        animatorVar.Value.SetFloat("Speed", 0f);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= waitDurationVar.Value)
        {
            stateVar.Value = PatrolBotState.Patrol;
            return Status.Success;
        }

        return Status.Running;
    }
}