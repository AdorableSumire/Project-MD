using UnityEngine;

public class WorldItem : MonoBehaviour
{
    [SerializeField] ItemData item;
    [SerializeField] int amount = 1;
    void OnTriggerEnter(Collider other) //item collide pick up
    {
        var inv = other.GetComponentInParent<Inventory>();
        if (inv == null) return;
        amount = inv.Add(item, amount);
        if (amount <= 0) Destroy(gameObject);
    }
}
