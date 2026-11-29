using UnityEngine;
using UnityEngine.Events;

public class CombatController : MonoBehaviour
{
    public enum TeamType
    {
        FRIENDLY,
        ENEMY
    }

    [SerializeField] private TeamType team;
    public TeamType Team { get => team; set => team = value; }
    [SerializeField] private int health;
    public int Health => health;
    [SerializeField] private int maxHealth;
    public int MaxHealth => maxHealth;
    public bool isDead => health <= 0;
    [SerializeField] private UnityEvent OnDeath = new UnityEvent();

    public void Damage(int amount, out bool isDead)
    {
        health -= amount;
        isDead = this.isDead;
        if(this.isDead) OnDeath.Invoke();
    }

    public void Damage(int amount) => Damage(amount, out _);

    public void Kill() {
        health = 0;
        OnDeath.Invoke();
    }

    public void Heal(int amount) => health = Mathf.Min(health + amount, maxHealth);
    public void FullHeal() => health = maxHealth;
}
