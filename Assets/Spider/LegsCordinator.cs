using System.Linq;
using UnityEngine;

public class LegsCordinator : MonoBehaviour
{
    [SerializeField] Transform[] targetsA;
    [SerializeField] Transform[] targetsB;

    [SerializeField] Transform body;
    [SerializeField] float stepRange = 1.0f;
    [SerializeField] float stepDuration = 0.2f;
    [SerializeField] float stepHeight = 2f;


    [SerializeField] float raycastLenght = 10f;
    [SerializeField] float raycastHeight = 5f;
    [SerializeField] float sphereRadius = 2f;


    [SerializeField] LayerMask walkSurface;



    private Leg[] legsA;
    private Leg[] legsB;

    private int turn = 0;


    void Start()
    {
        legsA = new Leg[targetsA.Length];
        legsB = new Leg[targetsB.Length];

        for (int i = 0; i < targetsA.Length; i++)
        {
            Leg leg = gameObject.AddComponent<Leg>();
            leg.body = body;
            leg.target = targetsA[i];
            leg.idlePosition = body.InverseTransformPoint(targetsA[i].position);
            leg.lastPosition = targetsA[i].position;
            leg.stepDuration = stepDuration;
            leg.stepHeight = stepHeight;
            leg.stepRange = stepRange;
            leg.raycastLenght = raycastLenght;
            leg.raycastHeight = raycastHeight;
            leg.sphereRadius = sphereRadius;
            leg.walkSurface = walkSurface;
            leg.canStep = true;
            legsA[i] = leg;
            targetsA[i].SetParent(null);
        }

        for (int i = 0; i < targetsB.Length; i++)
        {
            Leg leg = gameObject.AddComponent<Leg>();
            leg.body = body;
            leg.target = targetsB[i];
            leg.idlePosition = body.InverseTransformPoint(targetsB[i].position);
            leg.lastPosition = targetsB[i].position;
            leg.stepDuration = stepDuration;
            leg.stepHeight = stepHeight;
            leg.stepRange = stepRange;
            leg.raycastLenght = raycastLenght;
            leg.raycastHeight = raycastHeight;
            leg.sphereRadius = sphereRadius;
            leg.walkSurface = walkSurface;
            leg.canStep = false;
            legsB[i] = leg;
            targetsB[i].SetParent(null);
        }
    }

    private void Update()
    {
        Leg[] legs;
        Leg[] change;

        if (turn == 0)
        {
            legs = legsA;
            change = legsB;
        }
        else
        {
            legs = legsB;
            change = legsA;
        }

        for (int i = 0; i < legs.Length; i++)
        {
            if (legs[i].isStepping) return;
            if (legs[i].canStep && legs[i].needsStep) return;
        }

        bool otherNeedsStep = false;
        for (int i = 0; i < change.Length; i++)
        {
            if (change[i].needsStep)
            {
                otherNeedsStep = true;
                break;
            }
        }
        if (!otherNeedsStep) return;

        for (int i = 0; i < legs.Length; i++)
            legs[i].canStep = false;

        turn = (turn + 1) % 2;
        for (int i = 0; i < change.Length; i++)
            change[i].canStep = true;
    }

}