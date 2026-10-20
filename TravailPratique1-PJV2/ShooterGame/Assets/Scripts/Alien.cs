using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class Alien : MonoBehaviour
{
    GameObject goal;
    [SerializeField] Killable killable;
    [SerializeField] float speed = 3f;

    NavMeshAgent agent;
    bool isSpawning;

    float zigzagFrequency;

    void Awake()
    {
        goal = GameObject.Find("SpaceMarine");
        agent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        isSpawning = true;
        zigzagFrequency = Random.Range(2.3f, 4.8f);
        agent.enabled = false;

        if (goal != null)
        {
            transform.LookAt(GetGoalDirection());
        }
    }

    void Update()
    {
        if (goal == null)
            return;

        if (isSpawning)
            return;

        manageNavMesh();
        Vector3 target = CalculateZigzagTarget();
        Move(target);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isSpawning && collision.gameObject.CompareTag("Floor"))
        {
            isSpawning = false;
        }
    }

    void manageNavMesh()
    {
        if(!isSpawning)
        {
            agent.enabled = true;
            agent.speed = speed;
        }
    }

    Vector3 CalculateZigzagTarget()
    {
        Vector3 direction = goal.transform.position - transform.position;
        direction.Normalize();

        // Direction sur le côté pour le zigzag.
        Vector3 side = Vector3.Cross(Vector3.up, direction);

        // Fait varier doucement la largeur du zigzag.
        float amplitude = Mathf.Lerp( 1f, 2f, Mathf.PerlinNoise(Time.time * 0.5f, 0f));

        Vector3 forwardMovement = direction * 3f;
        Vector3 sidewaysMovement = side * Mathf.Sin(Time.time * zigzagFrequency) * amplitude;

        return transform.position + forwardMovement + sidewaysMovement;
    }

    void Move(Vector3 target)
    {

        if (agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(target);
        }
        else if (agent == null)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        }
    }

    Vector3 GetGoalDirection()
    {
        Vector3 target = goal.transform.position;
        target.y = transform.position.y;
        return target;
    }

    void hit()
    {
        killable.TakeDamage(1);
    }
}