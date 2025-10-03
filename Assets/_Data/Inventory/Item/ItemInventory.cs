using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ItemInventory
{
    protected int itemID;
    public int ItemID => itemID;
    [SerializeField] protected string itemName;
    public string ItemName => itemName;
    protected ItemProfileSO itemProfile;
    public ItemProfileSO ItemProfile => itemProfile;
    public int itemCount;

    public ItemInventory(ItemProfileSO itemProfile, int itemCount)
    {
        this.itemProfile = itemProfile;
        this.itemCount = itemCount;
        this.itemName = this.itemProfile.itemName;

    }

    public virtual void SetId(int id)
    {
        this.itemID = id;
    }

    public virtual void SetName(string name)
    {
        this.itemName = name;
    }

    public virtual string GetItemName()
    {
        if (this.itemName == null || this.itemName == "") return this.itemProfile.itemName;
        return this.ItemName;
    }

    public virtual bool Deduct(int number)
    {
        if (this.itemCount < number) return false;
        this.itemCount -= number;
        return true;
    }
}
