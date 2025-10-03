using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SaveManager : HungMonoBehaviour
{
    public abstract void SaveInit(string keyName, int number);
    public abstract int LoadInit(string keyName, int defaultValue = 0);
}
