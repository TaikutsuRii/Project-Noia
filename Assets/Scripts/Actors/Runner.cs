using UnityEngine;

public class Runner : Actor
{
    protected override void Awake()
    {
        base.Awake();
        maxHealth = 50f;
        currentHealth = maxHealth;
        moveSpeed = 7;
    }
    public override void PerformAttack()
    {
        Debug.Log("Ahahaha... swipe swipe... ahahha...");
    }
}
