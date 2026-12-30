using UnityEngine;

public class ParabolicProjectile : Projectile
{
    [SerializeField] protected float launchForce;
    [SerializeField] protected Rigidbody2D rb;
    [SerializeField] protected GameObject explosionPrefab;

    public override void Shoot() => rb.AddForce(launchForce * direction);

    protected override void OnFriendHit(CombatController hit) {}

    protected override void OnRivalHit(CombatController hit) => Explode();

    protected override void OnGroundHit(GameObject hit) => Explode();

    private void Explode()
    {
        Explosion explosion = Instantiate(explosionPrefab, this.transform.position, Quaternion.identity).GetComponent<Explosion>();
        explosion.Combat.Team = Team;
        if((this as IColourable).GetCurrentColourIndex(out int colourIndex))
            (explosion as IColourable).SetColour(colourIndex);
        Destroy(gameObject);
    }
}