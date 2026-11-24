using System;
using System.IO;
using System.Threading;

// Coordinates new maintenance and the preserved first recipe across contexts/processes.
// Every writer still uses its durable store CAS; the mutex covers the source-read window.
public sealed class DeliveryEquipmentWriteLock:IDisposable
{
    readonly Mutex mutex;
    bool held;
    DeliveryEquipmentWriteLock(string profile)
    {
        if(!Guid.TryParseExact(profile,"D",out var id)||id==Guid.Empty)throw new ArgumentException("Explicit profile lock required.");
        mutex=new Mutex(false,"DeadLetterEquipment-"+profile);
        try{held=mutex.WaitOne(TimeSpan.FromSeconds(10));}catch(AbandonedMutexException){held=true;}
        if(!held){mutex.Dispose();throw new IOException("Equipment transaction is busy; recover the pending request.");}
    }
    public static DeliveryEquipmentWriteLock Acquire(string profile)=>new(profile);
    public void Dispose(){if(held){held=false;mutex.ReleaseMutex();}mutex.Dispose();}
}
