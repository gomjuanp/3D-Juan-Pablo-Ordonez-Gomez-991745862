using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "NPC2 Cheering State", story: "Play cheering animation then return to patrol", category: "Action/FSM", id: "npc2_cheering_state")]
public partial class Npc2CheeringStateAction : Action
{
    private BlackboardVariable<NPC2State> stateVar;
    private BlackboardVariable<Animator> animatorVar;
    private BlackboardVariable<GameObject> playerVar;
    private BlackboardVariable<float> cheerDurationVar;
    private float timer;

    protected override Status OnStart()
    {
        BehaviorGraphAgent graphAgent = GameObject.GetComponent<BehaviorGraphAgent>();
        graphAgent.GetVariable("State", out stateVar);
        graphAgent.GetVariable("Animator", out animatorVar);
        graphAgent.GetVariable("Player", out playerVar);
        graphAgent.GetVariable("CheerDuration", out cheerDurationVar);

        if (playerVar.Value != null)
        {
            Vector3 lookDir = playerVar.Value.transform.position - GameObject.transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.01f)
                GameObject.transform.rotation = Quaternion.LookRotation(lookDir);
        }

        animatorVar.Value.SetFloat("Speed", 0f);
        animatorVar.Value.SetTrigger("Cheer");
        timer = 0f;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        timer += Time.deltaTime;
        if (timer >= cheerDurationVar.Value)
        {
            stateVar.Value = NPC2State.Patrol;
            return Status.Success;
        }
        return Status.Running;
    }
}