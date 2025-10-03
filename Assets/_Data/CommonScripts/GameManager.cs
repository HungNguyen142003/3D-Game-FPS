using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : HungSingleton<GameManager>
{
    [SerializeField] protected SaveManager save;
    public SaveManager Save => save;
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSaveManager();
    }
    protected virtual void LoadSaveManager()
    {
        if (this.save != null) return;
        this.save = GetComponentInChildren<SaveManager>();
        Debug.Log(transform.name + ": LoadSaveManager", gameObject);
    }

    public virtual void QuitGame()
    {
        InventoryManager.Instance.SaveGameData();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
