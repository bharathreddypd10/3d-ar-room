using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TapToPlaceObjectOnce : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private GameObject placeablePrefab;

    private bool hasPlacedObject = false;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        if (hasPlacedObject)
            return;

        if (!TryGetTapPosition(out var tapPosition))
            return;

        if (raycastManager.Raycast(tapPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            Instantiate(placeablePrefab, hitPose.position, hitPose.rotation);
            hasPlacedObject = true;
        }
    }

    private static bool TryGetTapPosition(out Vector2 tapPosition)
    {
#if ENABLE_INPUT_SYSTEM
        var touchscreen = Touchscreen.current;
        if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
        {
            tapPosition = touchscreen.primaryTouch.position.ReadValue();
            return true;
        }
#endif

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == UnityEngine.TouchPhase.Began)
            {
                tapPosition = touch.position;
                return true;
            }
        }

        tapPosition = default;
        return false;
    }
}
