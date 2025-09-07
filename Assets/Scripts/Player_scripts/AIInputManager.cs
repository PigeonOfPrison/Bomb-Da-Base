using System;
//using System.Numerics;
using UnityEngine;
//using Pathfinding;

public class AIInputManager : PlayerInputManager, IInputManager
{



    [SerializeField] private Transform target;
    [SerializeField] private float decisionInterval = 0.2f;
    [SerializeField] private float maxDistanceToTarget;
    private float lastDecisionTime;

    private void Start()
    {

    }

    private void Update()
    {
        if (Time.time >= lastDecisionTime + decisionInterval)
        {
            MakeAIDecision();
            lastDecisionTime = Time.time;
        }
    }

    private void MakeAIDecision()
    {
        if (target == null) return;

        float distanceToTarget = Vector2.Distance(transform.position, target.position);
        if (distanceToTarget > maxDistanceToTarget) return;

        Vector2 directionToTarget = target.position - transform.position;

        Vector2 newMoveVector = new (directionToTarget.x, 0);
    }

    
}