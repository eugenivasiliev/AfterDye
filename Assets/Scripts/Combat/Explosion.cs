using Tween;
using UnityEngine;

public class Explosion : MonoBehaviour, IColourable
{
    [SerializeField] private TweenV2 scaleTween;
    [SerializeField] private CombatController combat;
    [SerializeField] private int damage;
    [SerializeField] private SpriteRenderer sr;

    public Renderer Renderer => sr;

    void Start()
    {
        scaleTween.OnUpdate.AddListener(() => { this.transform.localScale = this.scaleTween.Value; });
        scaleTween.OnComplete.AddListener(() => { Destroy(gameObject); });
    }

    void Update()
    {
        scaleTween.Update(Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<CombatController>(out CombatController combat)
            && combat.Team != this.combat.Team)
        {
            combat.Damage(damage);
        }
    }
}
