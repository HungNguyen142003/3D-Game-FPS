using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnExitGame : ButtonAbstract
{
    protected override void OnClick()
    {
        GameManager.Instance.QuitGame();
    }
}
