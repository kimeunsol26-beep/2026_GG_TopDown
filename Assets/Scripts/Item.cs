using UnityEngine;
public class Item : MonoBehaviour
{
    public bool isMap = false;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Inventory inv = other.GetComponent<Inventory>();
            if (isMap) { inv.AddMap(); } else { inv.AddKey(); }
            Destroy(gameObject);
        }
    }
}
