using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    List<Enemy> enemies = new List<Enemy>();
    public List<Enemy> Enemies => this.enemies;
    Enemy smallestEnemey;
    Enemy biggestEnemy;

    private void Awake()
    {
        this.LoadEnemeies();
    }

    void Start()
    {
        this.LoadSmallestEnemy();
        this.LoadBiggestEnemy();
    }

    protected virtual void LoadSmallestEnemy()
    {
        Enemy fistEnemy = this.enemies[0];
        float smallestWeight = fistEnemy.GetMaxWeight();

        foreach (Enemy enemy in this.enemies)
        {
            float enemyWeight = enemy.GetWeight();
            if(enemyWeight < smallestWeight)
            {
                smallestWeight = enemyWeight;
                this.smallestEnemey = enemy;
            }
            Debug.Log(enemy.GetObjName());
        }
    }

    protected virtual void LoadBiggestEnemy()
    {
        Enemy fistEnemy = this.enemies[0];
        float biggestWeight = fistEnemy.GetMinWeight();

        foreach (Enemy enemy in this.enemies)
        {
            float enemyWeight = enemy.GetWeight();
            if (enemyWeight > biggestWeight)
            {
                biggestWeight = enemyWeight;
                this.biggestEnemy = enemy;
            }
            Debug.Log(enemy.GetObjName());
        }
    }
    protected virtual void LoadEnemeies()
    {
        foreach (Transform childObj in transform)
        {
            Enemy enemy = childObj.GetComponent<Enemy>();
            if (enemy == null) continue;
            this.enemies.Add(enemy);
        }
    }
}
