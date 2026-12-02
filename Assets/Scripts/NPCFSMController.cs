using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent), typeof(Animator), typeof(BehaviorGraphAgent))]
public class NPCFSMController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator animator;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        agent.updatePosition = true;
        agent.updateRotation = false;
    }

    private void OnAnimatorMove()
    {
        if (Time.deltaTime > 0f)
        {
            agent.velocity = animator.deltaPosition / Time.deltaTime;
        }
    }
}