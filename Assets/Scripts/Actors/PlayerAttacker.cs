using UnityEngine;

public class PlayerAttacker : MonoBehaviour
{
    public float attackerPower = 25f;

    private void Update()
    {
        //0 == LMB
        //1 = RMB
        //2 = MMB
        //IF WE CLICK ON ENEMIES THEY WILL GET DAMAGE
        //RAY CAST
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if(Physics.Raycast(ray, out RaycastHit hitInfo, 100f))
            {
                //We search exclusively for the enemy with Actor Derivation
                Actor targetActor = hitInfo.collider.GetComponent<Actor>();
                if(targetActor != null)
                {
                    Debug.Log($"Successfully attack an Actor: {targetActor.name}");

                    //POLYMORPHISM IN ACTION: Unity autmatically calls the child override
                    targetActor.TakeDamage(attackerPower);
                    targetActor.PerformAttack();
                }
            }
        }

    }
}
