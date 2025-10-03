using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputHotkeys : HungSingleton<InputHotkeys>
{
    protected bool isToggleInventoryUI = false;
    public bool IsToggleInventoryUI => isToggleInventoryUI;

    public bool isToggleMusic = false;
    public bool IsToggleMusic => isToggleInventoryUI;

    public bool isToggleSetting = false;
    public bool IsToggleSetting => isToggleInventoryUI;

    [SerializeField] protected KeyCode keyCode;
    public KeyCode KeyCode => keyCode;

    [SerializeField] protected bool isPlaceTower;
    public bool IsPlaceTower => isPlaceTower;


    protected virtual void Update()
    {
        this.OpenInventory();
        this.ToggleMusic();
        this.ToggleSetting();
        this.ToggleNumber();
    }

    protected virtual void OpenInventory()
    {
        this.isToggleInventoryUI = Input.GetKeyUp(KeyCode.I);
    }
    protected virtual void ToggleNumber()
    {
        this.isPlaceTower = Input.GetKey(KeyCode.C);

        for(int i = 0; i <= 9; i++)
        {
            KeyCode key = (KeyCode)System.Enum.Parse(typeof(KeyCode), "Alpha" + i);
            if (Input.GetKeyDown(key))
            {
                this.keyCode = this.keyCode == key ? KeyCode.None : key;
                break;
            }
        }
    }

    protected virtual void ToggleMusic()
    {
        this.isToggleMusic = Input.GetKeyUp(KeyCode.M);
    }

    protected virtual void ToggleSetting()
    {
        this.isToggleSetting = Input.GetKeyUp(KeyCode.N);
    }

}
