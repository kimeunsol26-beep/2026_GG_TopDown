using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneMove : MonoBehaviour
{
    public string sceneName;
    public bool resetData;
    public int needMaps = 0;
    public Talk lockedTalk;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameData.maps < needMaps)
            {
                if (lockedTalk != null) { lockedTalk.Say(); }
                return;
            }
            Go();
        }
    }
    public void Go()
    {
        if (resetData) { GameData.Reset(); }
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
