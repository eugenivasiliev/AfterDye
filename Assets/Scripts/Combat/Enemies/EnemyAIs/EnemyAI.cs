using UnityEngine;

public abstract class EnemyAI
{
    public EnemyController enemy;

    public abstract void OnEnter();
    public abstract void OnExit();
    public abstract void Update();

    public EnemyAI(EnemyController enemy)
    {
        this.enemy = enemy;
    }
}
