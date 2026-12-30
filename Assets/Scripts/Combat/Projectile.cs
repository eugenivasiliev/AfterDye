using UnityEngine;

public abstract class Projectile : MonoBehaviour, IColourable
{
    [SerializeField] protected SpriteRenderer sr;
    public Renderer Renderer => sr;
    [SerializeField] protected int damage;
    [SerializeField] protected CombatController.TeamType team;
    public CombatController.TeamType Team { get => team; set => team = value; }
    protected Vector2 direction;
    public Vector2 Direction { get => direction; set => direction = value; }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<CombatController>(out CombatController combat)) {
            if(combat.Team == team) OnFriendHit(combat);
            else OnRivalHit(combat);
        }

        if(collision.gameObject.layer == 0) OnGroundHit(collision.gameObject);
    }

    public abstract void Shoot();
    protected abstract void OnFriendHit(CombatController hit);
    protected abstract void OnRivalHit(CombatController hit);
    protected abstract void OnGroundHit(GameObject hit);
}
