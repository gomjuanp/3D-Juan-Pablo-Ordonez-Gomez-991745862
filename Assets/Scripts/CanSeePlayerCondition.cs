using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "Can See Player", story: "[Self] can see [Player] within [VisionRange]", category: "Conditions", id: "can_see_player_condition")]
public partial class CanSeePlayerCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Player;
    [SerializeReference] public BlackboardVariable<float> VisionRange;

    public override bool IsTrue()
    {
        if (Self?.Value == null || Player?.Value == null) return false;
        return VisionHelper.CanSeeTarget(Self.Value.transform, Player.Value.transform, VisionRange.Value, 90f);
    }
}