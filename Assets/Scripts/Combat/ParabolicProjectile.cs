using UnityEngine;

public class ParabolicProjectile : Projectile
{
    [SerializeField] protected float launchForce;
    [SerializeField] protected Rigidbody2D rb;
    [SerializeField] protected GameObject explosion;

    public override void Shoot() => rb.AddForce(launchForce * direction);

    protected override void OnFriendHit(CombatController hit) {}

    protected override void OnRivalHit(CombatController hit) => Explode();

    protected override void OnGroundHit(GameObject hit) => Explode();

    private void Explode()
    {
        Instantiate(explosion, this.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}