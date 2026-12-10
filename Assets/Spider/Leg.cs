using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Leg : MonoBehaviour
{
    public Transform body;
    public Transform target;
    public Vector3 lastPosition;
    public Vector3 idlePosition;
    public float stepRange;
    public float stepDuration;
    public float stepHeight;
    public float raycastLenght;
    public float raycastHeight;
    public float sphereRadius;
    
    public Vector3 spherePosition;

    public Vector3 sphereNormal;


    public LayerMask walkSurface;


    private Vector3 stepStart;
    private Vector3 stepEnd;
    private float stepProgress;
    private Quaternion stepStartRotation;
    private Quaternion stepEndRotation;


    public bool isStepping = false;
    public bool canStep = false;
    public bool needsStep;
    // For debug
    public bool drawSpheres = false;


    void Update()
    {
        Vector3 idealPosition = body.TransformPoint(idlePosition);
        Quaternion idealRotation = target.rotation;

        Vector3 rayOrigin = idealPosition + Vector3.up * raycastHeight;
        float rayDistance = raycastHeight + raycastLenght;
        if (Physics.SphereCast(rayOrigin, sphereRadius, Vector3.down, out RaycastHit hit, rayDistance, walkSurface))
        {
            idealPosition = hit.point;
            idealRotation = Quaternion.FromToRotation(target.up, hit.normal) * target.rotation;

            spherePosition = rayOrigin + Vector3.down * hit.distance;
            sphereNormal = hit.normal;
        }
        else
        {
            idealPosition = lastPosition;
        }

        needsStep = Vector3.Distance(lastPosition, idealPosition) > stepRange;

        if (isStepping && canStep)
        {
            stepProgress += Time.deltaTime / stepDuration;
            float t = Mathf.Clamp01(stepProgress);

            Vector3 pos = Vector3.Lerp(stepStart, stepEnd, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * stepHeight;

            target.position = pos;

            target.rotation = Quaternion.Slerp(stepStartRotation, stepEndRotation, t);

            if (t >= 1f)
            {
                isStepping = false;
                canStep = false;
                lastPosition = stepEnd;
            }
        }
        else if (!isStepping && canStep && needsStep)
        {
            isStepping = true;

            stepStart = target.position;
            stepEnd = idealPosition;

            stepStartRotation = target.rotation;
            stepEndRotation = idealRotation;

            stepProgress = 0.0f;
        }
    }

    void OnDrawGizmos()
    {
        if (target == null) return;

        Gizmos.color = Color.green;
        DrawCircle(target.position, stepRange, 32);

        if (body != null && Application.isPlaying)
        {
            Vector3 idealPosition = body.TransformPoint(idlePosition);

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(idealPosition, 0.02f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(target.position, idealPosition);

            if (drawSpheres)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(spherePosition, sphereRadius);
            }
        }
    }

    void DrawCircle(Vector3 center, float radius, int segments)
    {
        float angleStep = 2f * Mathf.PI / segments;
        Vector3 prev = center + new Vector3(radius, 0f, 0f);

        for (int i = 1; i <= segments; i++)
        {
            float angle = i * angleStep;
            Vector3 next = center + new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}