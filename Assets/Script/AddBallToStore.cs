using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Builds the ball shop as a grid of cards: picture, ability, stats and a buy/select button.
public class AddBallToStore : MonoBehaviour
{
    public List<GameObject> ballInStore;

    class Card { public Text button; public Image buttonImg; public int index; }
    readonly List<Card> cards = new List<Card>();

    public void createObjectInStore()
    {
        deleteAllObjectInStore();
        ballInStore = new List<GameObject>();
        cards.Clear();

        var rt = (RectTransform)transform;
        rt.pivot = new Vector2(.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        var grid = GetComponent<GridLayoutGroup>() ?? gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(136, 188);
        grid.spacing = new Vector2(10, 10);
        grid.padding = new RectOffset(16, 16, 16, 16);
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.constraint = GridLayoutGroup.Constraint.Flexible;
        var fit = GetComponent<ContentSizeFitter>() ?? gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        for (int i = 0; i < BallCatalog.All.Length; i++)
            ballInStore.Add(BuildCard(i));
        Refresh();
        Manager.manager.setCoinTextInStore();
    }

    GameObject BuildCard(int i)
    {
        var d = BallCatalog.All[i];
        var root = New("Card_" + d.name, transform, new Vector2(136, 188));
        var bg = root.gameObject.AddComponent<Image>();
        bg.sprite = UIKit.Round();
        bg.type = Image.Type.Sliced;
        bg.color = UIKit.Cream; UIKit.Toy(bg, 2.5f);
        bg.raycastTarget = false;

        var icon = New("Icon", root, new Vector2(72, 72), new Vector2(.5f, 1f), new Vector2(0, -44)).gameObject.AddComponent<Image>();
        icon.sprite = BallCatalog.Icon(i);
        icon.raycastTarget = false;
        icon.gameObject.AddComponent<Bob>();

        Plain(Txt(root, d.name.ToUpper(), 17, UIKit.Ink, new Vector2(0, -92), new Vector2(130, 20)));
        Plain(Txt(root, d.abilityName, 12, UIKit.Coral, new Vector2(0, -110), new Vector2(130, 16)));
        Plain(Txt(root, d.desc, 9, new Color32(0x6B, 0x52, 0x40, 255), new Vector2(0, -132), new Vector2(124, 28)));

        var btn = New("Button", root, new Vector2(104, 28), new Vector2(.5f, 0f), new Vector2(0, 20));
        var img = btn.gameObject.AddComponent<Image>();
        img.sprite = UIKit.Round();
        img.type = Image.Type.Sliced;
        UIKit.Toy(img, 2f);
        var b = btn.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        int idx = i;
        b.onClick.AddListener(() => Click(idx));
        btn.gameObject.AddComponent<PressScale>();
        var label = Txt(btn, "", 14, Color.white, Vector2.zero, new Vector2(104, 28));
        label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(.5f, .5f);
        cards.Add(new Card { button = label, buttonImg = img, index = i });
        return root.gameObject;
    }

    void Click(int i)
    {
        var m = Manager.manager;
        var d = BallCatalog.All[i];
        if (!m.ballBought.Contains(i))
        {
            if (m.coin < d.price) { Juice.Pulse(cards[i].buttonImg.rectTransform); return; }
            m.coin -= d.price;
            m.ballBought.Add(i);
            m.setCoinText();
        }
        CurrentBall.numberOfList = i;
        m.setCoinTextInStore();
        SaveSystem.SaveDataPlayer(m.stats, m.statsDate, m.coin, m.ballBought, CurrentBall.numberOfList);
        Refresh();
    }

    void Refresh()
    {
        var m = Manager.manager;
        foreach (var c in cards)
        {
            var d = BallCatalog.All[c.index];
            bool owned = m.ballBought.Contains(c.index);
            bool used = owned && CurrentBall.numberOfList == c.index;
            c.button.text = used ? "USED" : owned ? "SET" : $"BUY  {d.price}";
            c.buttonImg.color = used ? new Color32(0xB8, 0xA5, 0x8A, 255) : owned ? UIKit.Green : m.coin >= d.price ? UIKit.Amber : new Color32(0x8A, 0x66, 0x5A, 255);
        }
    }

    public void deleteAllObjectInStore()
    {
        if (ballInStore == null) return;
        foreach (var o in ballInStore) if (o) Destroy(o);
        ballInStore.Clear();
    }

    public void buttonTextSet() => Refresh();

    static RectTransform New(string name, Transform parent, Vector2 size, Vector2? anchor = null, Vector2? pos = null)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = anchor ?? new Vector2(.5f, .5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = pos ?? Vector2.zero;
        return rt;
    }

    static Text Plain(Text t) { t.GetComponent<Outline>().enabled = false; return t; }

    static Text Txt(Transform parent, string text, int size, Color color, Vector2 pos, Vector2 box)
    {
        var rt = New("Text", parent, box, new Vector2(.5f, 1f), pos);
        var t = rt.gameObject.AddComponent<Text>();
        t.font = UIKit.Font;
        t.text = text; t.fontSize = size; t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.raycastTarget = false;
        var o = rt.gameObject.AddComponent<Outline>();
        o.effectColor = new Color(UIKit.Ink.r, UIKit.Ink.g, UIKit.Ink.b, .9f);
        o.effectDistance = new Vector2(1.5f, -1.5f);
        return t;
    }
}
