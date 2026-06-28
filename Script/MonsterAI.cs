using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class MonsterAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform[] waypoints;

    [Header("Detection")]
    public float sightRange = 12f;
    public float fovAngle = 100f;
    public float attackRange = 2f;
    public float proximityRange = 4f;

    [Header("Speed")]
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 5.5f;

    [Header("Attack")]
    public float attackCooldown = 1.5f;

    [Header("Audio")]
    public AudioSource chaseAudioSource;
    public AudioClip chaseMusic;

    private bool chaseMusicPlaying = false;

    NavMeshAgent agent;
    Animator anim;

    enum State { Patrol, Chase, Attack }
    State state = State.Patrol;
    int waypointIndex = 0;
    float attackTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        yield return null;
        GoToNextWaypoint();
    }

    void Update()
    {
        switch (state)
        {
            case State.Patrol:
                HandlePatrol();
                break;

            case State.Chase:
                HandleChase();
                break;

            case State.Attack:
                HandleAttack();
                break;
        }

        // Chase music
        if (state == State.Chase)
        {
            if (!chaseMusicPlaying)
            {
                if (chaseAudioSource != null && chaseMusic != null)
                {
                    chaseAudioSource.clip = chaseMusic;
                    chaseAudioSource.loop = true;
                    chaseAudioSource.Play();
                }

                chaseMusicPlaying = true;
            }
        }
        else
        {
            if (chaseMusicPlaying)
            {
                if (chaseAudioSource != null)
                    chaseAudioSource.Stop();

                chaseMusicPlaying = false;
            }
        }

        anim.SetFloat("Speed", agent.velocity.magnitude / agent.speed, 0.1f, Time.deltaTime);
        anim.SetBool("isChasing", state == State.Chase);
    }

    void HandlePatrol()
    {
        agent.speed = patrolSpeed;

        if (CanSeePlayer() || CanSensePlayer())
        {
            state = State.Chase;
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
            GoToNextWaypoint();
    }

    void GoToNextWaypoint()
    {
        if (waypoints.Length == 0) return;
        if (!agent.isOnNavMesh) return;

        agent.SetDestination(waypoints[waypointIndex].position);
        waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    void HandleChase()
    {
        agent.speed = chaseSpeed;

        if (!agent.isOnNavMesh) return;

        if (!CanSeePlayer() && !CanSensePlayer())
        {
            state = State.Patrol;
            GoToNextWaypoint();
            return;
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            state = State.Attack;
            agent.ResetPath();
            return;
        }

        agent.SetDestination(player.position);
    }

    void HandleAttack()
    {
        agent.ResetPath();

        Vector3 dir = (player.position - transform.position).normalized;

        if (dir != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z));
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            state = State.Chase;
            return;
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            anim.SetTrigger("Attack");
            attackTimer = attackCooldown;
        }
    }

    bool CanSeePlayer()
    {
        if (LockerController.PlayerIsHidden)
            return false;

        Vector3 dir = player.position - transform.position;

        if (dir.magnitude > sightRange)
            return false;

        float angle = Vector3.Angle(transform.forward, dir);

        if (angle > fovAngle / 2f)
            return false;

        RaycastHit hit;
        Vector3 eyePos = transform.position + Vector3.up * 1.5f;

        if (Physics.Raycast(eyePos, dir.normalized, out hit, sightRange))
        {
            return hit.transform.CompareTag("Player");
        }

        return true;
    }

    bool CanSensePlayer()
    {
        if (LockerController.PlayerIsHidden)
            return false;

        float dist = Vector3.Distance(transform.position, player.position);
        return dist <= proximityRange;
    }

    void DealDamage()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= attackRange)
        {
            Debug.Log("Player hit!");
            GameOver.Instance.TriggerGameOver();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, proximityRange);
    }
}