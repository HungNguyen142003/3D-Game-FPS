using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public abstract class SliderAbstract : HungMonoBehaviour
{
    [SerializeField] protected Slider slider;

    protected override void Start()
    {
        base.Start();
        this.slider.onValueChanged.AddListener(OnSliderValueChanged);
    }
    protected override void LoadComponents()
    {
        base.LoadComponents();
        this.LoadSlider();
    }

    protected virtual void LoadSlider()
    {
        if (this.slider != null) return;
        this.slider = GetComponent<Slider>();
        Debug.Log(transform.name + ": LoadSlider", gameObject);
    }

    protected virtual void OnSliderValueChanged(float value)
    {
        //
    }
}
