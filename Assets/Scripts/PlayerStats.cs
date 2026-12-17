using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerStats : MonoBehaviour
{
    public TMP_Text statText;
    public GameObject gameOverPanel;
    void Start()
    {
        Time.timeScale = 1f;
        Refresh();
    }
    void Update()
    {
        bool q = Keyboard.current.qKey.wasPressedThisFrame;
        if (q && GameData.potions > 0 && Time.timeScale > 0f)
        {
            GameData.potions -= 1;
            AddHp(5);
        }
    }
    public void Refresh()
    {
        string a = "체력 " + GameData.hp + " / " + GameData.maxHp;
        string b = "\n공격력 " + GameData.attack;
        statText.text = a + b + "\n회복약 " + GameData.potions + "  (Q)" + "\n화염 " + GameData.fire + "  섬광 " + GameData.flash + "\n끈끈이 " + GameData.sticky;
    }
    public void AddHp(int amount)
    {
        GameData.hp += amount;
        if (GameData.hp > GameData.maxHp)
        {
            GameData.hp = GameData.maxHp;
        }
        Refresh();
    }
    public void AddAttack(int amount)
    {
        GameData.attack += amount;
        Refresh();
    }
    public void AddPotion(int amount)
    {
        GameData.potions += amount;
        Refresh();
    }
    public void Damage(int amount)
    {
        GameData.hp -= amount;
        Refresh();
        if (GameData.hp <= 0)
        {
            Time.timeScale = 0f;
            gameOverPanel.SetActive(true);
        }
    }
    public void Restart()
    {
        GameData.Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}