using UnityEngine;
using Lean.Touch;

public class DragObject : MonoBehaviour
{
    private Camera cam;
    private float distance;
    private bool isDragging;

    void Start()
    {
        cam = Camera.main;
    }

    void OnEnable()
    {
        LeanTouch.OnFingerDown += FingerDown;
        LeanTouch.OnFingerUp += FingerUp;
        LeanTouch.OnFingerUpdate += FingerUpdate;
    }

    void OnDisable()
    {
        LeanTouch.OnFingerDown -= FingerDown;
        LeanTouch.OnFingerUp -= FingerUp;
        LeanTouch.OnFingerUpdate -= FingerUpdate;
    }

    void FingerDown(LeanFinger finger)
    {
        Ray ray = cam.ScreenPointToRay(finger.ScreenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform == transform)
            {
                isDragging = true;
                distance = Vector3.Distance(cam.transform.position, transform.position);
            }
        }
    }

    void FingerUp(LeanFinger finger)
    {
        isDragging = false;
    }

    void FingerUpdate(LeanFinger finger)
    {
        if (!isDragging) return;

        Ray ray = cam.ScreenPointToRay(finger.ScreenPosition);
        Vector3 point = ray.GetPoint(distance);

        transform.position = point;
    }
}