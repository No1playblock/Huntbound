using System;
using System.Collections.Generic;

public sealed partial class DeliveryGrowthScreen
{
    sealed class NavigationEntry
    {
        public DeliveryGrowthUIContext context;
        public string material;
        public DeliveryGrowthUIPage materialReturn;
    }
    readonly List<NavigationEntry> navigation=new();
    NavigationEntry navigationCurrent;
    bool navigationRestoring;
    public Action<DeliveryGrowthScreen> CaptureNavigationTrail()
    {
        var trail=navigation.ToArray();
        return screen =>
        {
            screen.navigation.Clear();
            screen.navigation.AddRange(trail);
        };
    }

    void RememberNavigation()
    {
        var context=State.CaptureContext();
        if (context.page == DeliveryGrowthUIPage.Confirm) context.page = DeliveryGrowthUIPage.Maintenance;
        if(!navigationRestoring&&navigationCurrent!=null&&
            navigationCurrent.context.page!=context.page)
            navigation.Add(navigationCurrent);
        navigationCurrent=new NavigationEntry{context=context,material=SelectedMaterialId,materialReturn=MaterialsReturnPage};
    }
    bool RestoreNavigation()
    {
        if(navigation.Count==0)return false;
        var previous=navigation[navigation.Count-1];navigation.RemoveAt(navigation.Count-1);
        navigationRestoring=true;
        try
        {
            SelectedMaterialId=previous.material;MaterialsReturnPage=previous.materialReturn;
            if(!string.IsNullOrEmpty(previous.context.selectedInstanceId))State.Select(previous.context.selectedInstanceId);
            State.Navigate(previous.context.page,previous.context.materials);
        }
        finally{navigationRestoring=false;}
        return true;
    }
}
