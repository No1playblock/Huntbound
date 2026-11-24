using System;
using System.IO;
using UnityEngine;

public static class DeliveryEquipmentProduct
{
    static DeliveryEquipmentContext current,test;
    static DeliveryBakeryGrowthProductContext owner,testOwner;
    static IDeliveryProgressStore testStore,testProductionStore;
    static bool Isolated=>Application.isEditor&&Application.dataPath.Replace('\\','/').Contains("/evidence/");
    public static bool IsAvailable=>!Isolated||test!=null;
    public static DeliveryEquipmentContext CurrentOrNull=>Isolated&&test==null?null:Current;
    public static DeliveryEquipmentContext Current
    {
        get
        {
            if(Isolated&&test==null)throw new InvalidOperationException("Equipment evidence requires explicitly overridden stores.");
            var growth=DeliveryBakeryGrowthProduct.Current;
            if(test!=null)
            {
                if(test.ProfileId!=growth.ProfileId)throw new InvalidOperationException("Equipment test profile changed; install matching stores.");
                if(!ReferenceEquals(testOwner,growth)){test=Create(testStore,testProductionStore,growth.ProfileId);testOwner=growth;}
                return test;
            }
            if(current==null||current.ProfileId!=growth.ProfileId||!ReferenceEquals(owner,growth))
            {
                current=Create(new DeliveryProgressStore(Path.Combine(Application.persistentDataPath,"DeliveryEquipment","v1",growth.ProfileId+".json")),new DeliveryProgressStore(Path.Combine(Application.persistentDataPath,"DeliveryEquipment","production-v1",growth.ProfileId+".json")),growth.ProfileId);
                owner=growth;
            }
            return current;
        }
    }
    static DeliveryEquipmentContext Create(IDeliveryProgressStore store,IDeliveryProgressStore productionStore,string profile)
    {
        var context=new DeliveryEquipmentContext(store,DeliveryEquipmentCatalog.Load(),profile,productionStore,DeliveryProductionEquipmentCatalog.Load(),request=>DeliveryMaterialWalletProduct.Current.CanMaintain(request));
        context.currentMaintenanceWallet=()=>DeliveryMaterialWalletProduct.Current.Snapshot;
        return context;
    }
    public static void OverrideForTests(string profile,IDeliveryProgressStore store,IDeliveryProgressStore productionStore=null)
    {
        if(!Isolated)throw new InvalidOperationException("Equipment overrides are restricted to evidence projects.");
        var growth=DeliveryBakeryGrowthProduct.Current;
        if(growth.ProfileId!=profile)throw new InvalidOperationException("Equipment override must match the current growth profile.");
        productionStore??=new EmptyTestStore();
        var replacement=Create(store,productionStore,profile);
        testStore=store;testProductionStore=productionStore;testOwner=growth;test=replacement;
    }
    sealed class EmptyTestStore:IDeliveryProgressStore
    {string raw;public string Read()=>raw;public void CompareExchange(string expected,string next){if(raw!=expected)throw new IOException("Test equipment CAS conflict.");raw=next;}}
}
