using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingRightHand_target : HungMonoBehaviour
{
    protected override void ResetValue()
    {
        base.ResetValue();
        transform.localPosition = new Vector3(0.219f, -0.012f, 0.23f);
        transform.localRotation = Quaternion.Euler(6.499f, -88.786f, -85.754f);
    }
}
