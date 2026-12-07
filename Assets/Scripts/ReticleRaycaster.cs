
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ReticleRaycaster : MonoBehaviour
{
    [Header("Referências AR")]
    [SerializeField] private ARRaycastManager raycastManager;

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    // Só use SurfacePosition e SurfaceNormal quando HasSurface for true.
    public bool HasSurface { get; private set; }
    public Vector3 SurfacePosition { get; private set; }
    public Vector3 SurfaceNormal { get; private set; }

    void Awake()
    {
        if (raycastManager == null)
            Debug.LogError("ReticleRaycaster: ARRaycastManager não foi atribuído no Inspector.", this);
    }

    void Update()
    {
        CheckSurface();
    }

    private void CheckSurface()
    {
        HasSurface = false;

        if (raycastManager == null)
            return;

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);

        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            SurfacePosition = hitPose.position;
            SurfaceNormal = hitPose.rotation * Vector3.up;

            HasSurface = true;
        }
    }
}
