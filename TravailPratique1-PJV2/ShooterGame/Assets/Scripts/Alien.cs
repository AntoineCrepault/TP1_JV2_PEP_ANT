using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using System.Collections;

public class Alien : Killable
{
    [SerializeField] private UnityEvent<Transform> alienDied;
    [SerializeField] float speed = 3f;
    [SerializeField] ParticleSystem deathParticle;
    AudioSource deathSound;
    GameObject body;
    NavMeshAgent agent;
    Rigidbody rb;
    GameObject goal;
    Collider collider;
    bool isSpawning;
    float zigzagFrequency;


    IEnumerator DeathEffect()
    {
        StopPhysics();
        body.SetActive(false);
        agent.enabled = false;
        collider.enabled = false;

        deathParticle.gameObject.SetActive(true);
        deathParticle.Play();

        while (deathParticle.IsAlive(true))
            yield return null;

        base.OnDeath();
    }


    void Awake()
    {
        deathSound = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
        agent = GetComponent<NavMeshAgent>();
        body = transform.Find("Body").gameObject;
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        body.SetActive(true);
        collider.enabled = true;

        StopPhysics();

        deathParticle.gameObject.SetActive(false);
        zigzagFrequency = Random.Range(2.3f, 4.8f);
        agent.enabled = false;
        isSpawning = true;

        if (goal != null)
            transform.LookAt(GetGoalDirection());
    }

    public override void Update()
    {
        base.Update();

        if (isDying)
        {
            StopPhysics();
            return;
        }

        if (goal == null || isSpawning) return;

        manageNavMesh();

        Vector3 target = CalculateZigzagTarget();

        Move(target);
    }

    void OnCollisionEnter(Collision collision)
    {
        isSpawning = false;

        if (collision.gameObject.CompareTag("Projectile"))
        {
            hit(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            Kill();
        }
    }

    public void AddListener(CollectiblesManager manager)
    {
        alienDied.AddListener(manager.AlienDied);
    }

    public void SetGoal(GameObject spaceMarine)
    {
        goal = spaceMarine;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Kill();
        }
        if (other.gameObject.CompareTag("Projectile"))
        {
            hit(other.gameObject);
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

    void hit(GameObject gameObject)
    {
        Projectile projectile = gameObject.GetComponent<Projectile>();
        TakeDamage(projectile.getDamage());
    }

    protected override void OnDeath()
    {
        alienDied.Invoke(transform);
        deathSound.Play();
        StartCoroutine(DeathEffect());
    }

    void StopPhysics()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}