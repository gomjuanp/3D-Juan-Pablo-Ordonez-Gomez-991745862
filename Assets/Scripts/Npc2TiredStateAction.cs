using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NPC2 Tired State", story: "Rest in idle then return to patrol", category: "Action/FSM", id: "npc2_tired_state")]
public partial class Npc2TiredStateAction : Action
{
    private BlackboardVariable<NPC2State> stateVar;
    private BlackboardVariable<Animator> animatorVar;
    private BlackboardVariable<float> tiredDurationVar;
    private float timer;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("Animator", out animatorVar);
        graphAgent.GetVariable("TiredDuration", out tiredDurationVar);

        animatorVar.Value.SetFloat("Speed", 0f);
        timer = 0f;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= tiredDurationVar.Value)
        {
            stateVar.Value = NPC2State.Patrol;
            return Status.Success;
        }
        return Status.Running;
    }
}