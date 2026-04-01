
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;



public interface IBWeapon
{
    //public void onUse(float intensity);  // called when the weapon is used
    //public void onUseEnd(float intensity, int hits); // called when the weapon performs its action, the hits parameter is the number of times the weapon hits its target during its use
    void SetTarget(Transform target);
    void Initialize();
    void SetSO(BWeaponSO so);
    void OnStart(); // called when the weapon starts being used
    void OnUpdate(float deltaTime); // called every frame while the weapon is being used
    void OnEnd(); // called when the weapon stops being used
    void OnWindowEnd(); // called when the weapon's window ends
    void OnWindowUpdate(float deltaTime); // called every frame while the Boos is in the window state
}
public class BWeaponRuntime
{

    public float Weight { private set; get; }
    
    public float StarveDelta { private set; get; }
    public float WindowTime { private set; get; }
    public float Duration { private set; get; }
    
    

    

    public BWeaponRuntime(BWeaponSO so)
    {
        Weight = so.initialWeight;
        StarveDelta = so.starvationDelta;
        WindowTime = so.windowTime;
        Duration = so.duration;
        
    }

    public void Starve()
    {
        Weight += StarveDelta;
    }
    
    

}
public class BWeaponManager
{
    public enum MState { Active, Window, Waiting, Init }
    public List<BWeaponRuntimeSOInstance> weapons;
    public BWeaponRuntimeSOInstance CurrentWeapon { private set; get; }
    RTimer windowTimer;
    RTimer activeTimer;
    private MState _state;
    public MState State { private set {
            if (value == MState.Init)  _state = MState.Waiting;
            else { _state = value; OnStateChange?.Invoke(value); }
        } get => _state; }


    event Action<MState> OnStateChange;

    public BWeaponManager(List<BWeaponSO> sos)
    {
        weapons = new List<BWeaponRuntimeSOInstance>();
        
        InitializeWeapons(sos);
        windowTimer = new RTimer(0);
        activeTimer = new RTimer(0);
        activeTimer.OnTimeEnd += () => State = MState.Window;
        windowTimer.OnTimeEnd += () => State = MState.Waiting;
        OnStateChange += n =>
        {
            
            GameObject instance = CurrentWeapon.Instance;
            switch (n)
            {
                case MState.Active:
                    if (instance != null)
                    {
                        instance.SetActive(true);
                        instance.GetComponent<IBWeapon>().OnStart();
                        
                    }
                    activeTimer.Resume(); 
                    break;
                case MState.Window:
                    if (instance != null) instance.GetComponent<IBWeapon>().OnEnd();
                    
                    windowTimer.Resume();
                    break;
                case MState.Waiting:
                    instance.GetComponent<IBWeapon>().OnWindowEnd();
                    instance.SetActive(false);
                    PoolWeapon();
                    
                    
                    break;

            }
        };

    }
    public void InitializeWeapons(List<BWeaponSO> sos)
    {
        foreach (BWeaponSO so in sos)
        {
            GameObject instance = null;
            if (so.prefab != null)
            {


                instance = UnityEngine.Object.Instantiate(so.prefab);
                instance.GetComponent<IBWeapon>().SetSO(so);
                instance.GetComponent<IBWeapon>().Initialize();

                instance.name = so.name;
                instance.SetActive(false);


            }
            weapons.Add(new BWeaponRuntimeSOInstance(so, instance));
        }
            State = MState.Init;
    }
    public void Reset(List<BWeaponSO> sos)
    {
        weapons.Clear();
        InitializeWeapons(sos);
        activeTimer.Reset();
        windowTimer.Reset();

    }

    public BWeaponRuntimeSOInstance Start()
    {
        return PoolWeapon();
    }

    public BWeaponRuntimeSOInstance PoolWeapon()
    {
        //Pooling
        float maxWeight = weapons.Max(w => w.Runtime.Weight);
        BWeaponRuntimeSOInstance pooled = weapons.FirstOrDefault(w => w.Runtime.Weight == maxWeight);
        try
        {
            //Starving
            foreach (BWeaponRuntimeSOInstance weapon in weapons)
            {
                if (weapon.SO.id != pooled.SO.id)
                {
                    weapon.Runtime.Starve();
                }
            }
            //Updating
            activeTimer.Duration = pooled.Runtime.Duration;
            windowTimer.Duration = pooled.Runtime.WindowTime;
            
            
            CurrentWeapon = pooled;
            State = MState.Active;

        }
        catch (Exception)
        {

            Console.WriteLine("No weapons to pool");
        }
        
        return pooled;
    }
    
    public (bool, bool) TickTimers(bool checkActive, bool checkWindow, float delta)
    {
        bool ca = activeTimer.TickTime(checkActive, delta);
        bool cw = windowTimer.TickTime(checkWindow, delta);
        if (ca) CurrentWeapon.Instance.GetComponent<IBWeapon>().OnUpdate(delta);
        if (cw) CurrentWeapon.Instance.GetComponent<IBWeapon>().OnWindowUpdate(delta);
        return (ca, cw);
    }

    public string DebugString()
    {
        string s = "";
        foreach (BWeaponRuntimeSOInstance weapon in weapons)
        {
            s += $"Weapon: {weapon.SO.weaponName} Weight: {weapon.Runtime.Weight}\n";
        }
        return s;
    }
}
public struct BWeaponRuntimeSOInstance
{

    public BWeaponRuntimeSOInstance(BWeaponSO so, GameObject instance)
    {
        _so = so;
        _runtime = new BWeaponRuntime(so);
        _instance = instance;
    }
    private BWeaponRuntime _runtime;
    private BWeaponSO _so;
    private GameObject _instance;

    public BWeaponRuntime Runtime
    {
        get => _runtime;
        private set => _runtime = value;
    }

    public BWeaponSO SO
    {
        get => _so;
        set
        {
            _so = value;
            _runtime = new BWeaponRuntime(value);
        }
    }

    public GameObject Instance
    {
        get => _instance;
        set => _instance = value;
    } 
}

