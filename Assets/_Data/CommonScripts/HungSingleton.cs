using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class HungSingleton<T> : HungMonoBehaviour where T : HungMonoBehaviour
{
    private static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null) Debug.Log("Singleton");
            return _instance;
        }
    }

    protected override void Awake()
    {
        base.Awake();
        this.LoadInstance();
    }

    protected virtual void LoadInstance()
    {
        if (_instance == null)
        {
            _instance = this as T;
            if (transform.parent == null) DontDestroyOnLoad(gameObject);
            return;
        }

        if (_instance != null) Debug.Log("Another instance");
    }
}
