using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BGMSlider : MonoBehaviour
{
    [SerializeField] private Slider _bgmSlider;


    public void OnBGMVolumeChanged()
    {
        float value = _bgmSlider.value;
        SoundManager.Instance.SetBGMVolume(value);
    }
}
