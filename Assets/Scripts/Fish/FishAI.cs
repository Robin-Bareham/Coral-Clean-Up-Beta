
using UnityEngine;

public class FishAI : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float swimSpeed = 2f;
    [SerializeField] private float turnSpeed = 2f;

    [Header("Wandering")]
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float changeDirectionTime = 3f;

    [Header("Nose Detection")]
    [SerializeField] private Transform nose;
    [SerializeField] private float detectionDistance = 5f;
    [SerializeField] private LayerMask obstacleMask;

    private Rigidbody rBody;
    private Vector3 swimDirection;
    private Vector3 startPosition;
    //directionTimer defines time spent travelling in a single direction. Randomised in ChooseNewDirection()
    private float directionTimer;

    private void Start()
    {
        rBody = GetComponent<Rigidbody>();

        startPosition = transform.position;

        ChooseNewDirection();
    }

    private void FixedUpdate()
    {
        directionTimer -= Time.fixedDeltaTime;

        //Add trigger for collision detection when implemented
        if (directionTimer <= 0f)
        {
            ChooseNewDirection();
        }
        else
        {
            NoseDetection();
        }

        // Move forward
        rBody.linearVelocity = swimDirection * swimSpeed;

        // Smoothly rotate towards movement direction
        if (swimDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(swimDirection);

            rBody.MoveRotation(Quaternion.Slerp(rBody.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
        }

        // Stay within the wandering area
        Vector3 offset = transform.position - startPosition;

        if (offset.magnitude > wanderRadius)
        {
            swimDirection = -offset.normalized;
            directionTimer = changeDirectionTime;
        }
    }

    private void ChooseNewDirection()
    {
        swimDirection = Random.insideUnitSphere.normalized;

        directionTimer = Random.Range(changeDirectionTime * 0.5f, changeDirectionTime * 1.5f);
    }

    private bool NoseDetection()
    {
        if (Physics.Raycast(nose.position, nose.forward, out RaycastHit hit, detectionDistance, obstacleMask))
        {
            Debug.DrawRay(nose.position, nose.forward * detectionDistance, Color.red);

            // Turn away from the obstacle
            swimDirection = Vector3.Reflect(swimDirection,hit.normal).normalized;

            return true;
        }

        Debug.DrawRay(nose.position, nose.forward * detectionDistance, Color.green);

        return false;
    }
}
