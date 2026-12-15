using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Stop And Count Player", story: "Stop [NavMeshAgent] and count player if [HasSpottedPlayer] is false", category: "Action/BT", id: "stop_and_count_player")]
public partial class StopAndCountPlayerAction : Action
{
    [SerializeReference] public BlackboardVariable<NavMeshAgent> NavMeshAgent;
    [SerializeReference] public BlackboardVariable<Animator> Animator;
    [SerializeReference] public BlackboardVariable<bool> HasSpottedPlayer;

    protected override Status OnStart()
    {
        if (NavMeshAgent?.Value != null) NavMeshAgent.Value.isStopped = true;
        if (Animator?.Value != null) Animator.Value.SetFloat("Speed", 0f);

        if (HasSpottedPlayer != null && !HasSpottedPlayer.Value)
        {
            HasSpottedPlayer.Value = true;
            StatsManager.IncrementPlayerSpotted();
            GameHUD.Instance?.Refresh();
        }

        return Status.Success;
    }
}