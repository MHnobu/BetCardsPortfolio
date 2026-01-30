using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SESlider : MonoBehaviour
{
    [SerializeField] Slider _seSlider;

    public void OnSEVolumeChanged()
    {
        float value = _seSlider.value;
        SoundManager.Instance.SetSEVolume(value);
    }
}
