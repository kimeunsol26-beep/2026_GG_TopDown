using UnityEngine;
public static class GameData
{
    public static int maxHp = 10;
    public static int hp = 10;
    public static int attack = 2;
    public static int potions = 0;
    public static int keys = 0;
    public static int maps = 0;
    public static int fire = 0, flash = 0, sticky = 0;
    public static int flower = 0, mushroom = 0, jelly = 0, moss = 0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init() { Reset(); }
    public static void Reset()
    {
        maxHp = 10;
        hp = 10;
        attack = 2;
        potions = 0;
        keys = 0;
        maps = 0;
        fire = 0; flash = 0; sticky = 0;
        flower = 0; mushroom = 0; jelly = 0; moss = 0;
    }
}
