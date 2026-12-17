using UnityEngine;

// 대화(Talk)가 붙은 NPC에 같이 붙이면, 그 NPC와 대화가 끝났을 때 목표가 바뀜
// Quest : 씬의 목표 창 오브젝트 (비워 두면 알아서 찾음)
// New Quest : 바뀔 목표 (비워 두면 창이 사라짐)
// Only Once : 체크하면 처음 대화할 때 한 번만 바뀜
public class QuestOnTalk : MonoBehaviour
{
    public QuestHUD quest;
    [TextArea(2, 4)] public string newQuest = "";
    public bool onlyOnce = true;

    Talk talk;
    bool talking = false;
    bool done = false;

    void Awake()
    {
        talk = GetComponent<Talk>();
    }

    void Update()
    {
        if (talk == null || talk.dialogueBox == null) { return; }
        DialogueBox box = talk.dialogueBox;

        if (box.isOpen && box.nearTalk == talk)
        {
            talking = true;
        }
        else if (talking && !box.isOpen)
        {
            talking = false;
            if (onlyOnce && done) { return; }
            done = true;
            if (quest == null) { quest = FindFirstObjectByType<QuestHUD>(); }
            if (quest != null) { quest.Set(newQuest); }
        }
    }
}
