using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnSettingToggle : ButtonAbstract
{
    protected virtual void LateUpdate()
    {
        this.HotkeyToggleMusic();
    }

    protected override void OnClick()
    {
        UISetting.Instance.Toggle();
    }

    protected virtual void HotkeyToggleMusic()
    {
        if (InputHotkeys.Instance.isToggleSetting) UISetting.Instance.Toggle();
    }
}
