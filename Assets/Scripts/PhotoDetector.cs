using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PhotoDetector : MonoBehaviour
{
    [Header("Detection Settings")]
    public float maxPhotoRange = 20f;
    public LayerMask detectableLayers = ~0;
    [Range(0f, 3f)]
    public float centerWeight = 1.0f;

    public TMP_Text statusText;

    public string IdentifySubject()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            SetMessage("No camera tagged 'MainCamera' found.");
            return null;
        }

        // invisible sphere around the camera's position with radius = maxPhotoRange.
        Collider[] nearbyColliders = Physics.OverlapSphere(cam.transform.position, maxPhotoRange, detectableLayers);
        //make invisible planes for what the camera can see (which is called the frustum. cool fancy word)
        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(cam);

        //tracking what has been checked already and storing the best subject and score
        HashSet<Photographable> checkedSubjects = new HashSet<Photographable>();
        Photographable bestSubject = null;
        float bestScore = float.MaxValue;

        foreach (Collider col in nearbyColliders)
        {
            //looking for the photographable component
            Photographable subject = col.GetComponentInParent<Photographable>();

            //skip if null or already checked
            if (subject == null || checkedSubjects.Contains(subject))
            {
                continue;
            }

            checkedSubjects.Add(subject);

            //vector for centre point
            Vector3 targetPos = col.bounds.center;
            //vector from camera to target
            Vector3 toTarget = targetPos - cam.transform.position;
            //distance to target
            float distance = toTarget.magnitude;

            //if it's too far away, skip it
            if (distance > maxPhotoRange)
            {
                continue;
            }

            // check if the target is within the camera's frustum (field of view)
            if (!GeometryUtility.TestPlanesAABB(frustumPlanes, col.bounds))
            {
                continue;
            }

            // convert the target's world position to viewport coordinates (0-1 range)
            Vector3 viewportPos = cam.WorldToViewportPoint(targetPos);

            //reject everything that's behind the camera or outside the viewport
            if (viewportPos.z <= 0f || viewportPos.x < 0f || viewportPos.x > 1f || viewportPos.y < 0f || viewportPos.y > 1f)
            {
                continue;
            }

            // converts distance into a 0..1 scale relative to maxPhotoRange.
            // Mathf.Max(0.01f, maxPhotoRange) prevents dividing by zero if someone sets maxPhotoRange to 0.
            float normalizedDistance = distance / Mathf.Max(0.01f, maxPhotoRange);


            // measures how far the object is from the centre. smaller number = closer to centre.
            float centerOffset = Vector2.Distance(
                new Vector2(viewportPos.x, 
                viewportPos.y), 
                new Vector2(0.5f, 0.5f));

            // combining distance and center offset into a score. lower score = better subject.
            float score = normalizedDistance + (centerOffset * centerWeight);

            // Uses the score to work out if this is the best subject to photograph (closest to center and closest to player)
            if (score < bestScore)
            {
                bestScore = score;
                bestSubject = subject;
            }
        }

        if (bestSubject != null)
        {
            SetMessage("Photo taken of: " + bestSubject.subjectName);
            return bestSubject.subjectName;
        }
        else
        {
            SetMessage("No photographable subject in camera view.");
            return null;
        }
    }

    private void SetMessage(string message)
    {
        Debug.Log(message);

        if (statusText != null)
        {
            statusText.text = message;
        }
    }
}