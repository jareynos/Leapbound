using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    public Transform cameraPivot;

    [Header("Distance")]
    public float maxDistance = 4f;
    public float minDistance = 1.2f;
    public float smoothSpeed = 12f;

    [Header("Collision")]
    public float sphereRadius = 0.3f;
    public float collisionOffset = 0.05f;
    public LayerMask collisionLayers;

    float currentDistance;

    void Start()
    {
        currentDistance = maxDistance;
    }

    void LateUpdate()
    {
        if (!cameraPivot) return;

        Vector3 pivotPos = cameraPivot.position;
        Vector3 direction = -cameraPivot.forward;

        float targetDistance = maxDistance;

        if (Physics.SphereCast(
            pivotPos,
            sphereRadius,
            direction,
            out RaycastHit hit,
            maxDistance,
            collisionLayers,
            QueryTriggerInteraction.Ignore
        ))
        {
            targetDistance = Mathf.Clamp(
                hit.distance - collisionOffset,
                minDistance,
                maxDistance
            );
        }

        currentDistance = Mathf.Lerp(
            currentDistance,
            targetDistance,
            Time.deltaTime * smoothSpeed
        );

        transform.position = pivotPos + direction * currentDistance;
    }
}
