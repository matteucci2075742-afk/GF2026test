
using UnityEngine;

public class EnemyLogic : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 3f;
    [SerializeField] private Transform[] patrolPoints;

    private int currentPoint = 0;

    [SerializeField] private float sightRange = 10f;
    [SerializeField] private float sightAngle = 60f;
    [SerializeField] private float forgetTime = 2f;
    [SerializeField] private float stopDistance = 1.5f;

    private bool isFollowing = false;
    private float lastSeenTime = 0f;
    private Vector3 lastKnownPosition;

    [SerializeField] private float hitCooldown = 1f;
    private float lastHitTime = 0f;

    private int direction = 1;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (CanSeePlayer())
        {
            isFollowing = true;
            lastSeenTime = Time.time;
            lastKnownPosition = target.position;
        }
        else
        {
            if (Time.time - lastSeenTime > forgetTime && isFollowing)
            {
                isFollowing = false;
                ReturnToPatrol();
            }
        }

        if (isFollowing)
        {
            MoveTo(lastKnownPosition, true);
        }
        else
        {
            Patrol();
        }
    }

    bool CanSeePlayer()
    {
        if (target == null) return false;

        Vector3 dirToPlayer = target.position - transform.position;

        float distance = dirToPlayer.magnitude;

        if (distance > sightRange) return false;

        float angle = Vector3.Angle(transform.forward, dirToPlayer);

        if (angle > sightAngle / 2f) return false;

        if (Physics.Raycast(transform.position, dirToPlayer.normalized, out RaycastHit hit, sightRange))
        {
            return hit.transform == target || hit.transform.IsChildOf(target);
        }

        return false;
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        Vector3 targetPos = patrolPoints[currentPoint].position;
        targetPos.y = rb.position.y;

        MoveTo(targetPos, false);

        if (Vector3.Distance(rb.position, targetPos) < 0.3f)
        {
            currentPoint += direction;

            if (currentPoint >= patrolPoints.Length)
            {
                direction = -1;
                currentPoint = patrolPoints.Length - 2;
            }
            else if (currentPoint < 0)
            {
                direction = 1;
                currentPoint = 1;
            }

            if (patrolPoints.Length == 1)
            {
                currentPoint = 0;
            }
        }
    }

    void MoveTo(Vector3 destination, bool chasing)
    {
        destination.y = rb.position.y;

        Vector3 dir = destination - rb.position;
        dir.y = 0;

        float distance = dir.magnitude;

        if (chasing && distance < stopDistance)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        if (distance < 0.1f)
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            return;
        }

        Vector3 horizontalVelocity = dir.normalized * speed;

        rb.linearVelocity = new Vector3(
            horizontalVelocity.x,
            rb.linearVelocity.y,
            horizontalVelocity.z
        );

        Quaternion targetRot = Quaternion.LookRotation(dir);

        rb.MoveRotation(
            Quaternion.Euler(0, targetRot.eulerAngles.y, 0)
        );
    }

    public void CheckPlayerContact(Collider other)
    {
        HealthSystem health = other.GetComponentInParent<HealthSystem>();

        if (health == null) return;

        if (!health.gameObject.CompareTag("Player")) return;

        if (Time.time - lastHitTime < hitCooldown) return;

        health.TakeDamage();

        lastHitTime = Time.time;
    }

    void ReturnToPatrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        float minDistance = float.MaxValue;
        int nearestIndex = 0;

        for (int i = 0; i < patrolPoints.Length; i++)
        {
            float dist = Vector3.Distance(transform.position, patrolPoints[i].position);

            if (dist < minDistance)
            {
                minDistance = dist;
                nearestIndex = i;
            }
        }

        currentPoint = nearestIndex;
    }
}
