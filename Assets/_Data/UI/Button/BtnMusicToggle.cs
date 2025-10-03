using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BtnMusicToggle : ButtonAbstract
{
    protected virtual void LateUpdate()
    {
        this.HotkeyToggleMusic();
    }

    protected override void OnClick()
    {
        SoundManager.Instance.ToggleMusic();
    }

    protected virtual void HotkeyToggleMusic()
    {
        if (InputHotkeys.Instance.isToggleMusic) SoundManager.Instance.ToggleMusic();
    }
}
