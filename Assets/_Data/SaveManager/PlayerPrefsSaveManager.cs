using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrefsSaveManager : SaveManager
{
    public override int LoadInit(string keyName, int defaultValue = 0)
    {
        if (string.IsNullOrEmpty(keyName))
        {
            Debug.LogError("Key name cannot be null");
            return defaultValue;
        }

        if (PlayerPrefs.HasKey(keyName))
        {
            int value = PlayerPrefs.GetInt(keyName);
            Debug.Log($"Load value {value} for key {keyName}");
            return value;
        }
        else
        {
            Debug.LogWarning($"Load value {keyName} not found");
            return defaultValue;
        }
    }

    public override void SaveInit(string keyName, int number)
    {
        if (string.IsNullOrEmpty(keyName))
        {
            Debug.LogError("Key name cannot be null");
        }
        PlayerPrefs.SetInt(keyName, number);
        PlayerPrefs.Save();
        Debug.Log($"save {number} with key {keyName}");

    }
}
