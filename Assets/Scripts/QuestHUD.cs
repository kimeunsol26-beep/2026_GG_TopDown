using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 오른쪽 위 "목표" 창
// 씬에 빈 오브젝트를 하나 만들고 이 컴포넌트를 붙이면 됨
// Start Text : 씬이 시작될 때 목표 (비워 두면 창이 안 뜸)
// 다른 오브젝트의 이벤트(On Pick, On Win, On Choice)에서 QuestHUD.Set 을 고르고 글자를 적으면 목표가 바뀜
// 글 안에 \n 을 적으면 줄이 바뀜
public class QuestHUD : MonoBehaviour
{
    [TextArea(2, 4)] public string startText = "";
    public TMP_FontAsset font;
    public Vector2 position = new Vector2(-24, -24);
    public Vector2 size = new Vector2(460, 140);
    public float titleSize = 30;
    public float textSize = 28;

    GameObject root;
    TMP_Text body;
    bool changed = false;

    void Start()
    {
        if (!changed) { Set(startText); }
    }

    public void Set(string text)
    {
        if (root == null) { Build(); }
        changed = true;
        text = text.Replace("\\n", "\n");
        body.text = text;
        root.SetActive(text != "");
    }

    public void Hide()
    {
        Set("");
    }

    void Build()
    {
        if (font == null)
        {
            TMP_Text sample = FindFirstObjectByType<TMP_Text>(FindObjectsInactive.Include);
            if (sample != null) { font = sample.font; }
        }

        root = new GameObject("QuestCanvas");
        root.transform.SetParent(transform, false);
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject panel = new GameObject("QuestPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(root.transform, false);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
        panel.GetComponent<Image>().color = new Color(0.17f, 0.14f, 0.22f, 0.85f);

        MakeText(panel.transform, "목표", titleSize, new Color(0.95f, 0.76f, 0.31f), new Vector2(20, -12), new Vector2(size.x - 40, 40));
        body = MakeText(panel.transform, "", textSize, Color.white, new Vector2(20, -52), new Vector2(size.x - 40, size.y - 60));
    }

    TMP_Text MakeText(Transform parent, string s, float fontSize, Color c, Vector2 pos, Vector2 sz)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (font != null) { t.font = font; }
        t.text = s;
        t.fontSize = fontSize;
        t.color = c;
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = new Vector2(0, 1);
        r.anchorMax = new Vector2(0, 1);
        r.pivot = new Vector2(0, 1);
        r.anchoredPosition = pos;
        r.sizeDelta = sz;
        return t;
    }
}
