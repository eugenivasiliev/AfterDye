using System;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyAIType
{
    LateralWalkAI
}

public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemyAI currentAI;
    [SerializeField] private EnemyAIType startAI;
    public EnemyAIType? nextAI = null;
    [SerializeField] private BlackBoard bb;
    public BlackBoard BB { get => bb; set => bb = value; }

    void Start()
    {
        currentAI = GetEnemyAI(startAI);
        currentAI.OnEnter();
    }

    void Update()
    {
        if(nextAI is EnemyAIType type)
        {
            currentAI.OnExit();
            currentAI = GetEnemyAI(type);
            currentAI.OnEnter();
        }

        currentAI.Update();
    }

    public EnemyAI GetEnemyAI(EnemyAIType type)
    {
        switch(type)
        {
            case EnemyAIType.LateralWalkAI:
                return new LateralWalkAI(this);
            default:
                Debug.LogError("AI not implemented!");
                return null;
        }
    }

    [Serializable]
    public struct BlackBoard
    {
        public Rigidbody2D rb;
        public float speed;
        public Collider2D frontCheck;
    }
}
