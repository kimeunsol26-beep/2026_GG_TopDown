using UnityEngine;
using TMPro;
public class Inventory : MonoBehaviour
{
    public int keys = 0;
    public int maps = 0;
    public TMP_Text keyText;
    void Start()
    {
        keys = GameData.keys;
        maps = GameData.maps;
        Refresh();
    }
    public void AddKey()
    {
        keys += 1;
        GameData.keys = keys;
        Refresh();
    }
    public void AddMap()
    {
        maps += 1;
        GameData.maps = maps;
        Refresh();
    }
    void Refresh()
    {
        if (keyText != null) { keyText.text = "열쇠 " + keys + "   지도 " + maps; }
    }
}
