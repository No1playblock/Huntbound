using UnityEngine.UIElements;

public sealed partial class ChapterDispatchScreen
{
    void InitializeReceiptTheme()
    {
        Root.styleSheets.Add(Required<StyleSheet>("Delivery/ChapterDispatchUI/ReceiptTheme"));
        var panel = Root.Q("chapterDispatchPanel");
        panel.Insert(0, HistoryArt("ux29-inventory-background", "history04-background"));
        panel.Add(HistoryArt("int076-receipt-perimeter", "history04-perimeter"));
        panel.Add(HistoryArt("int076-hub-icon-emblem", "history04-emblem"));

        var detail = Root.Q("chapterBody").parent;
        var paper = HistoryArt("int076-receipt-paper", "history04-paper");
        paper.style.unitySliceScale = 1086f / 1293f;
        detail.Insert(0, paper);
        detail.Add(HistoryArt("int076-receipt-clip", "history04-clip-left"));
        detail.Add(HistoryArt("int076-receipt-clip", "history04-clip-right"));
    }

    VisualElement ReceiptPaper(VisualElement body)
    {
        var paper=new VisualElement { name="ux29ChapterReceiptPaper" };
        paper.AddToClassList("ux29-chapter-paper");
        DeliveryUiKit.Apply(paper,"ux29-growth-receipt-paper");
        var clip=DeliveryUiKit.Image("ux29-growth-receipt-clip");
        clip.AddToClassList("ux29-chapter-clip-left");paper.Add(clip);
        var secondClip=DeliveryUiKit.Image("ux29-growth-receipt-clip");
        secondClip.AddToClassList("ux29-chapter-clip-right");paper.Add(secondClip);
        body.Add(paper);
        return paper;
    }

    static VisualElement HistoryArt(string id, string style, string name = null)
    {
        var art = new VisualElement { name = name, pickingMode = PickingMode.Ignore };
        art.AddToClassList("history04-art");
        art.AddToClassList(style);
        DeliveryUiKit.Apply(art, id);
        return art;
    }
}
