using UnityEngine;
using UnityEngine.InputSystem;
 
 
public class GrappleHook : MonoBehaviour
{
 
    [SerializeField] InputAction hookAction = new InputAction(type: InputActionType.Button);      // Grappelhook button 
    [SerializeField] float maxGrappleDistance = 60f;        // Grappel distance
    [SerializeField] LayerMask grappleMask;     // What i can grab
    [SerializeField] float spring = 4.5f;       // Rope internal Pull
    [SerializeField] float damper = 7f;
    [SerializeField] float massScale = 4.5f;
    [SerializeField, Range(0f, 1f)] float maxRopeFactor = 0.8f;
    [SerializeField] float pullForce = 20f;     // Extra pull force
    [SerializeField] float stopPullDistance = 3f;
    [SerializeField] float ropeWidth = 0.05f;
 
    Transform cam;
    Rigidbody playerRb;
    LineRenderer rope;
    SpringJoint joint;
    Vector3 grapplePoint;
 
    public bool IsGrappling => joint != null;
    public Vector3 GrapplePoint => grapplePoint;
    public float MaxGrappleDistance => maxGrappleDistance;
    public LayerMask GrappleMask => grappleMask;
 
    void Awake()
    {
        rope = GetComponent<LineRenderer>();
        rope.positionCount = 0;
        rope.useWorldSpace = true;
        rope.startWidth = ropeWidth;
        rope.endWidth = ropeWidth;
        rope.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
 
        playerRb = GetComponentInParent<Rigidbody>();
        cam = Camera.main.transform;
    }
 
    void Update()
    {
        if (hookAction.WasPressedThisFrame()) StartGrapple();
        else if (hookAction.WasReleasedThisFrame()) StopGrapple();
    }
 
    void FixedUpdate()
    {
        if (!IsGrappling) return;
 
        Vector3 toPoint = grapplePoint - playerRb.position;
        float distance = toPoint.magnitude;
 
        // Reels in the rope gets so it shorter as you get closer,
        joint.maxDistance = Mathf.Min(joint.maxDistance, distance);
 
        // Extra boost towards the hooks
        if (distance > stopPullDistance && pullForce > 0f)
        {
            Vector3 direction = toPoint / distance;   // Same as toPoint.normalized
            playerRb.AddForce(direction * pullForce, ForceMode.Acceleration);
        }
    }
 
 
    void LateUpdate()
    {
        if (!IsGrappling) return;
        rope.SetPosition(0, transform.position);   // Start at the hand
        rope.SetPosition(1, grapplePoint);         // End where the hook hit
    }
 
    void StartGrapple()
    {
        StopGrapple(); // Falesave
 
        if (!Physics.Raycast(cam.position, cam.forward, out RaycastHit hit,
                             maxGrappleDistance, grappleMask, QueryTriggerInteraction.Ignore))
            return; // Missed
 
        grapplePoint = hit.point;
 
        // Add a spring between the player and the hit point
        joint = playerRb.gameObject.AddComponent<SpringJoint>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedAnchor = grapplePoint;
        float distance = Vector3.Distance(playerRb.position, grapplePoint);
        joint.maxDistance = distance * maxRopeFactor;
        joint.minDistance = 0f;
        joint.spring = spring;
        joint.damper = damper;
        joint.massScale = massScale;
 
        rope.positionCount = 2;  // Showes rope
 
    }
 
    void StopGrapple()
    {
        if (joint != null) Destroy(joint);
        joint = null;
        rope.positionCount = 0;   // Hides rope
    }
 
    // Turns the button on so it starts listening
    void OnEnable()
    {
        hookAction.Enable();
    }
 
    void OnDisable()
    {
        hookAction.Disable();
        StopGrapple();
    }
}
 