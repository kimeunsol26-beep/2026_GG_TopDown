using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
public class BattleScreen : MonoBehaviour
{
    public GameObject panel;
    public Image enemyImage;
    public TMP_Text enemyText;
    public TMP_Text messageText;
    public TMP_Text[] menuTexts;
    public BattleAction[] actions;
    public PlayerStats playerStats;
    public int potionHeal = 5;
    public bool inBattle = false;
    private Battle enemy;
    private int enemyHp;
    private int cursor = 0, startFrame = 0;
    private bool slow = false;
    private bool potionMenu = false; // 물약을 고르는 중인지
    public void StartBattle(Battle target)
    {
        enemy = target;
        enemyHp = enemy.hp;
        enemyImage.sprite = enemy.picture;
        cursor = 0; startFrame = Time.frameCount;
        slow = false;
        potionMenu = false;
        inBattle = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
        messageText.text = enemy.startText;
    }
    void LateUpdate()
    {
        if (inBattle && Time.frameCount > startFrame)
        {
            Keyboard kb = Keyboard.current;
            bool up = kb.upArrowKey.wasPressedThisFrame;
            bool down = kb.downArrowKey.wasPressedThisFrame;
            if (up && cursor > 0) { cursor -= 1; }
            int count = actions.Length;
            if (potionMenu) { count = 5; }
            if (down && cursor < count - 1) { cursor += 1; }
            Draw();
            if (kb.eKey.wasPressedThisFrame)
            {
                if (potionMenu) { SelectPotion(cursor); }
                else { actions[cursor].onSelect.Invoke(); }
            }
        }
    }
    void Draw()
    {
        enemyText.text = enemy.enemyName + "  체력 " + enemyHp;
        int top = 0; // 메뉴 칸보다 행동이 많으면 커서를 따라 목록이 내려감
        if (cursor >= menuTexts.Length) { top = cursor - menuTexts.Length + 1; }
        for (int i = 0; i < menuTexts.Length; i++)
        {
            int n = top + i;
            string mark = "   ";
            if (n == cursor) { mark = "> "; }
            if (potionMenu)
            {
                string[] names = PotionNames();
                if (n < names.Length) { menuTexts[i].text = mark + names[n]; }
                else { menuTexts[i].text = ""; }
            }
            else if (n < actions.Length)
            {
                menuTexts[i].text = mark + actions[n].text;
            }
            else { menuTexts[i].text = ""; }
        }
    }
    public void Attack()
    {
        enemyHp -= GameData.attack;
        if (enemyHp <= 0) { Win(); }
        else
        {
            string a = enemy.enemyName + "에게 " + GameData.attack;
            EnemyTurn(a + " 피해!");
        }
    }
    // 전투 메뉴의 "물약"을 누르면 물약 목록이 열림
    public void UsePotion()
    {
        potionMenu = true;
        cursor = 0;
        messageText.text = "어떤 물약을 쓸까?";
    }
    string[] PotionNames()
    {
        return new string[] {
            "회복약 " + GameData.potions,
            "화염 물약 " + GameData.fire,
            "섬광 물약 " + GameData.flash,
            "끈끈이 물약 " + GameData.sticky,
            "돌아가기" };
    }
    void SelectPotion(int n)
    {
        potionMenu = false;
        cursor = 0;
        if (n == 0) { Heal(); }
        else if (n == 1) { ThrowFire(); }
        else if (n == 2) { ThrowFlash(); }
        else if (n == 3) { ThrowSticky(); }
        else { messageText.text = ""; }
    }
    void Heal()
    {
        if (GameData.potions > 0)
        {
            GameData.potions -= 1;
            playerStats.AddHp(potionHeal);
            EnemyTurn("물약으로 체력 회복!");
        }
        else { messageText.text = "물약이 없다."; }
    }
    void Win()
    {
        End();
        enemy.onWin.Invoke();
        Destroy(enemy.gameObject);
    }
    public void ThrowFire() { Throw(ref GameData.fire, "불", 6, "화염 물약"); }
    public void ThrowFlash() { Throw(ref GameData.flash, "빛", 3, "섬광 물약"); }
    public void ThrowSticky() { Throw(ref GameData.sticky, "물", 2, "끈끈이 물약"); }
    void Throw(ref int count, string kind, int power, string name)
    {
        if (count <= 0) { messageText.text = name + "이 없다."; return; }
        count -= 1;
        playerStats.Refresh();
        int damage = power;
        string mark = "";
        if (enemy.weak == kind) { damage *= 2; mark = "! 약점이다"; }
        enemyHp -= damage;
        if (enemyHp <= 0) { Win(); return; }
        string a = name + "! " + damage + " 피해" + mark;
        if (kind == "빛") { messageText.text = a + " 적이 눈이 부셔 움직이지 못한다."; return; }
        if (kind == "물") { slow = true; }
        EnemyTurn(a);
    }
    void EnemyTurn(string message)
    {
        int hit = enemy.attack;
        if (slow) { hit -= 1; slow = false; }
        messageText.text = message + " 반격 -" + hit;
        if (GameData.hp <= hit) { End(); }
        playerStats.Damage(hit);
    }
    public void Run()
    {
        End();
        enemy.Rest();
    }
    void End()
    {
        inBattle = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }
}