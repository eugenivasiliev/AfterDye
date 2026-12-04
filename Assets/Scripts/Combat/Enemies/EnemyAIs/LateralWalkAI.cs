using System.Collections.Generic;
using UnityEngine;

public class LateralWalkAI : EnemyAI
{
    public LateralWalkAI(EnemyController enemy) : base(enemy) {}
    private int direction = 1;

    public override void OnEnter() {}

    public override void OnExit() {}

    public override void Update()
    {
        List<Collider2D> colliders = new List<Collider2D>{};
        if(enemy.BB.frontCheck.GetContacts(colliders) > 0) {
            direction *= -1;
            enemy.gameObject.transform.rotation *= Quaternion.AngleAxis(180, Vector3.up);
        }

        enemy.BB.rb.linearVelocity = enemy.BB.speed * direction * Vector2.right;
    }
}
