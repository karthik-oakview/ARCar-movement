using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class CarSpawner : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject carPrefab;

    private bool spawned = false;
    static List<ARRaycastHit> hits = new();

    void Update()
    {
        if (spawned)
            return;

        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            Instantiate(carPrefab, hits[0].pose.position, Quaternion.identity);
            spawned = true;
        }
    }
}