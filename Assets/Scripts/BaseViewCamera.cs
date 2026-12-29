using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class BaseViewCamera : MonoBehaviour
{
    [System.Serializable]
    private class Viewpoint
    {
        public Transform position;
        public Transform target;
    }

    [SerializeField] private Viewpoint[] viewpoints = new Viewpoint[0];
    [SerializeField] private float transitionSeconds = 0.8f;

    //TODO - Replace with proper input mapping
    [SerializeField]
    private InputAction previous = new InputAction("Previous", InputActionType.Button, "<Keyboard>/leftArrow");
    [SerializeField]
    private InputAction next = new InputAction("Next", InputActionType.Button, "<Keyboard>/rightArrow");

    private int index;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private float elapsed;
    private bool moving;

    public bool CanEnter()
    {
        if (viewpoints == null || viewpoints.Length == 0)
        {
            Debug.LogError("Add at least one base viewpoint.", this);
            return false;
        }

        for (int i = 0; i < viewpoints.Length; i++)
        {
            if (!IsViewpointValid(i))
            {
                Debug.LogError($"Viewpoint {i} needs separate position and target markers.", this);
                return false;
            }
        }

        return true;
    }

    private void OnEnable()
    {
        moving = false;
        index = 0;
        if (!CanEnter()) return;
        if (!IsViewpointValid(index)) return;

        Vector3 point = viewpoints[index].position.position;

        Quaternion rotation = GetViewpointRotation(index);
        transform.SetPositionAndRotation(point, rotation);
        previous.Enable();
        next.Enable();
    }

    private void OnDisable()
    {
        previous.Disable();
        next.Disable();
        moving = false;
    }

    private void Update()
    {
        if (next.WasPressedThisFrame()) NextView();
        else if (previous.WasPressedThisFrame()) PreviousView();
    }

    public void NextView()
    {
        Step(1);
    }

    public void PreviousView()
    {
        Step(-1);
    }

    private void Step(int direction)
    {
        if (!isActiveAndEnabled || viewpoints.Length < 2) return;

        int destination = (index + direction + viewpoints.Length) % viewpoints.Length;

        if (!IsViewpointValid(index)) return;

        startPosition = transform.position;
        startRotation = transform.rotation;

        index = destination;
        elapsed = 0f;
        moving = true;
    }

    private void LateUpdate()
    {
        if (!IsViewpointValid(index)) return;

        Vector3 point = viewpoints[index].position.position;
        Quaternion rotation = GetViewpointRotation(index);

        if (moving)
        {
            elapsed += Time.unscaledDeltaTime;

            if (elapsed < transitionSeconds)
            {
                float t = Mathf.SmoothStep(0f, 1f, elapsed / transitionSeconds);

                point = Vector3.Lerp(startPosition, point, t);

                rotation = Quaternion.Slerp(startRotation, rotation, t);
            }
            else
            {
                moving = false;
            }
        }

        transform.SetPositionAndRotation(point, rotation);
    }    

    private bool IsViewpointValid(int i)
    {
        if (viewpoints == null || i < 0 || i >= viewpoints.Length) return false;

        Viewpoint view = viewpoints[i];

        if (view == null || view.position == null || view.target == null) return false;

        Vector3 direction = view.target.position - view.position.position;

        return direction.sqrMagnitude >= 0.000001f;
    }

    private Quaternion GetViewpointRotation(int i)
    {
        Viewpoint view = viewpoints[i];

        Vector3 direction = view.target.position - view.position.position;

        Vector3 up = Vector3.up;

        if (Mathf.Abs(Vector3.Dot(direction.normalized, Vector3.up)) > 0.9999f)
        {
            up = Vector3.forward;
        }            

        return Quaternion.LookRotation(direction, up);
    }

}