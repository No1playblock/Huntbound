using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    private Button attackPressButton;
    private int? attackPressPointer;

    // Combat attack is one physical down, never release-time click or held repeat.
    private void BindAttackPress(Button button)
    {
        attackPressButton=button;button.clickable=null;
        button.RegisterCallback<PointerDownEvent>(evt=>
        {
            if(evt.button!=0 || attackPressPointer.HasValue || ApprovedInputBlocked)return;
            attackPressPointer=evt.pointerId;button.CapturePointer(evt.pointerId);
            Command(DeliveryAction.Attack);evt.StopPropagation();
        });
        button.RegisterCallback<PointerUpEvent>(evt=>
        {
            if(evt.button!=0 || attackPressPointer!=evt.pointerId)return;
            ClearAttackPress();evt.StopPropagation();
        });
        button.RegisterCallback<PointerCancelEvent>(evt=> { if(attackPressPointer==evt.pointerId)ClearAttackPress(); });
        button.RegisterCallback<PointerCaptureOutEvent>(evt=> { if(attackPressPointer==evt.pointerId)attackPressPointer=null; });
    }
    private void ClearAttackPress()
    {
        var pointerId=attackPressPointer;attackPressPointer=null;
        if(pointerId.HasValue && attackPressButton!=null && attackPressButton.HasPointerCapture(pointerId.Value))
            attackPressButton.ReleasePointer(pointerId.Value);
    }
}
