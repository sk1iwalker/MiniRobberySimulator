using UnityEngine;
using UnityEngine.AI;
public class NpcWander : MonoBehaviour
{
    [SerializeField] private float wanderRadius = 15f;
    [SerializeField] private float waitTime = 3f;
    [SerializeField] private float walkSpeed = 1.5f;

    private NavMeshAgent agent;
    private Animator animator;
    private float waitTimer;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        agent.speed = walkSpeed;
        MoveToRandomPoint();
    }

    private void Update()
    {
        if (!agent.isOnNavMesh) return;

        bool isMoving = agent.velocity.sqrMagnitude > 0.05f;
        if (animator != null)
        {
            animator.SetBool("IsWalking", isMoving);
        }

        if (!agent.pathPending && agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.2f))
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                MoveToRandomPoint();
            }
        }
    }

    private void MoveToRandomPoint()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius + transform.position;
        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}