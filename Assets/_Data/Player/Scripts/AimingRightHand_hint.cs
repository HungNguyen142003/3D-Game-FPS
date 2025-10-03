using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimingRightHand_hint : HungMonoBehaviour
{
    protected override void ResetValue()
    {
        base.ResetValue();
        transform.localPosition = new Vector3(0.245f, -0.017f, -0.05f);
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }
}
