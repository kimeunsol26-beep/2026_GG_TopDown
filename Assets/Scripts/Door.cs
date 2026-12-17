using UnityEngine;
using UnityEngine.Tilemaps;
public class Door : MonoBehaviour
{
    public Transform target;
    public GameObject prompt;
    public DialogueBox dialogueBox;
    public int needKeys = 0;
    public int needMaps = 0;
    public Talk lockedTalk;
    public Tilemap doorTilemap;
    public TileBase openTile;
    private Transform player;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            player = other.transform;
            prompt.SetActive(true);
            dialogueBox.nearDoor = this;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);
            dialogueBox.nearDoor = null;
        }
    }
    public void Use()
    {
        Inventory inventory = player.GetComponent<Inventory>();
        if (inventory.keys >= needKeys && inventory.maps >= needMaps)
        {
            if (needKeys > 0 || needMaps > 0) { OpenDoorTile(); }
            player.position = target.position;
        }
        else { lockedTalk.Say(); }
    }
    void OpenDoorTile()
    {
        if (doorTilemap == null)
        {
            foreach (Tilemap tm in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            {
                if (tm.name == "Wall") { doorTilemap = tm; break; }
            }
        }
        if (doorTilemap == null) { return; }
        Vector3Int cell = doorTilemap.WorldToCell(transform.position);
        if (openTile != null) { doorTilemap.SetTile(cell, openTile); }
        else { doorTilemap.SetTile(cell, null); }
    }
}
