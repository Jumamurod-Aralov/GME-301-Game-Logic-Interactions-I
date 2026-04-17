using UnityEngine;
using UnityEngine.AI;

public class AI_Movement : MonoBehaviour
{
    [Header("Points")]
    public Transform startPoint;
    public Transform endPoint;

    private NavMeshAgent agent;

    [Header("Settings")]
    public float stoppingDistance = 0.3f;
    public bool moveOnStart = true;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (moveOnStart && endPoint != null)
        {
            MoveToEnd();
        }
    }

    // 🔹 Move to End Point
    public void MoveToEnd()
    {
        if (endPoint != null)
        {
            agent.SetDestination(endPoint.position);
        }
    }

    // 🔹 Move to Start Point
    public void MoveToStart()
    {
        if (startPoint != null)
        {
            agent.SetDestination(startPoint.position);
        }
    }

    // 🔹 Stop Movement
    public void Stop()
    {
        agent.ResetPath();
    }

    // 🔹 Check if reached destination
    public bool HasReachedDestination()
    {
        return !agent.pathPending && agent.remainingDistance <= stoppingDistance;
    }

    private void Update()
    {
        // Example: auto detect arrival
        if (HasReachedDestination())
        {
            OnReachedDestination();
        }
    }

    // 🔹 Event Hook (extend this!)
    protected virtual void OnReachedDestination()
    {
        Debug.Log("Reached Destination");

        // Example behavior:
        // Move back to start (simple loop)
        if (agent.destination == endPoint.position)
        {
            MoveToStart();
        }
        else
        {
            MoveToEnd();
        }
    }
}