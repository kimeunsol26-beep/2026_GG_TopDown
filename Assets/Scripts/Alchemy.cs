using UnityEngine;
// 가마솥에 붙임. 재료(Pickup의 On Pick)와 가마솥 대화(Talk의 On Choice)에서 연결해서 씀
// 우물물은 가마솥 옆에 늘 있으니 따로 세지 않음
public class Alchemy : MonoBehaviour
{
    public PlayerStats playerStats;
    public Talk resultTalk; // 결과를 말해 줄 대화 (Lines 1줄짜리)

    public void AddFlower() { GameData.flower += 1; }
    public void AddMushroom() { GameData.mushroom += 1; }
    public void AddJelly() { GameData.jelly += 1; }
    public void AddMoss() { GameData.moss += 1; }

    public void MakeHeal()   // 들꽃 + 우물물
    {
        if (GameData.flower > 0) { GameData.flower -= 1; GameData.potions += 1; Say("회복약이 됐다!"); }
        else { Say("들꽃이 없다."); }
    }
    public void MakeFire()   // 붉은 버섯 + 슬라임 젤리
    {
        if (GameData.mushroom > 0 && GameData.jelly > 0)
        {
            GameData.mushroom -= 1; GameData.jelly -= 1; GameData.fire += 1;
            Say("화염 물약이 됐다!");
        }
        else { Say("붉은 버섯과 슬라임 젤리가 필요해."); }
    }
    public void MakeFlash()  // 반딧불 이끼 + 우물물
    {
        if (GameData.moss > 0) { GameData.moss -= 1; GameData.flash += 1; Say("섬광 물약이 됐다!"); }
        else { Say("반딧불 이끼가 없다."); }
    }
    public void MakeSticky() // 슬라임 젤리 + 우물물
    {
        if (GameData.jelly > 0) { GameData.jelly -= 1; GameData.sticky += 1; Say("끈끈이 물약이 됐다!"); }
        else { Say("슬라임 젤리가 없다."); }
    }
    void Say(string text)
    {
        if (playerStats != null) { playerStats.Refresh(); }
        if (resultTalk != null && resultTalk.lines.Length > 0)
        {
            resultTalk.lines[0].text = text;
            resultTalk.Say();
        }
    }
}
