using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    int currentHp = 100;
    int maxHp = 100;
    float weight = 2.5f;
    bool isDead = true;
    bool isBoos = true;

    EnemyHead head = new EnemyHead();
    EnemyHeart heart = new EnemyHeart();

    protected abstract string GetName();
    int GetCurrentHp()
    {
        return this.currentHp;
    }

    float GetWeight()
    {
        return this.weight;
    }

    bool IsBoos()
    {
        return this.isBoos;
    }
    public void Moving()
    {
        string logMessage = this.GetName() + " Moving";
        Debug.Log(logMessage);
    }
}
