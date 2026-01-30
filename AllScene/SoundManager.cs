using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Audio;
using UnityEngine.UI;

public enum BGM
{
    BGM_Title = 0,
    BGM_Main = 1,
    BGM3 = 2,
}

public enum SE
{
    SE_Coin = 0,
    SE_Distribute = 1,
    SE_Tap = 2,
}

[System.Serializable]
public class BGMData
{
    public AudioClip _bgmClip;
    [Range(0, 1)] public float _bgmVolume = 1;
}

[System.Serializable]
public class SEData
{
    public AudioClip _seClip;
    [Range(0, 1)] public float _seVolume = 1;
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private AudioMixerGroup _seAudioMixerGroup;
    [SerializeField] private AudioMixerGroup _bgmAudioMixerGroup;
    [SerializeField] private int _bgmAudioSourceNum = 2;
    [SerializeField] private int _seAudioSourceNum = 10;
    [SerializeField] private List<BGMData> _bgmData;
    [SerializeField] private List<SEData> _seData;
    private List<AudioSource> _bgmAudioSources = new List<AudioSource>();
    private List<AudioSource> _seAudioSources = new List<AudioSource>();
    private AudioSource _currentBGMAudioSource;
    private BGM? _currentBGM = null;

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }

        // SoundManagerにAudioSourceを指定数アタッチ
        for(int i = 0; i < _bgmAudioSourceNum; i++)
        {
            _bgmAudioSources.Add(gameObject.AddComponent<AudioSource>());
            _bgmAudioSources[i].loop = true;
            _bgmAudioSources[i].outputAudioMixerGroup = _bgmAudioMixerGroup;
        }
        for(int i = 0; i < _seAudioSourceNum; i++)
        {
            _seAudioSources.Add(gameObject.AddComponent<AudioSource>());
            _seAudioSources[i].loop = false;
            _seAudioSources[i].outputAudioMixerGroup = _seAudioMixerGroup;
        }
    }

    /// <summary>
    /// 未使用のBGM用の AudioSource を返します
    /// もし全て使用中なら新しく AudioSource をアタッチしてそれを返します
    /// </summary>
    /// <returns>BGM用の AudioSource を返します</returns>
    private AudioSource GetUnusedBGMAudioSource()
    {
        for (int i = 0; i < _bgmAudioSources.Count; i++)
        {
            if(_bgmAudioSources[i].isPlaying == false) return _bgmAudioSources[i];
        }

        _bgmAudioSources.Add(gameObject.AddComponent<AudioSource>());
        _bgmAudioSources.Last().outputAudioMixerGroup = _bgmAudioMixerGroup;
        return _bgmAudioSources.Last();
    }

    /// <summary>
    /// 未使用のSE用の AudioSource を返します
    /// もし全ての使用中なら新しく AudioSource をアタッチしてそれを返す
    /// </summary>
    /// <returns>SE用の AudioSource を返します</returns>
    private AudioSource GetUnusedSEAudioSource()
    {
        for (int i = 0; i < _seAudioSources.Count; i++)
        {
            if(_seAudioSources[i].isPlaying == false) return _seAudioSources[i];
        }

        _seAudioSources.Add(gameObject.AddComponent<AudioSource>());
        _seAudioSources.Last().outputAudioMixerGroup = _seAudioMixerGroup;
        return _seAudioSources.Last();
    }

    /// <summary>
    /// BGMSliderの値が変更された時に呼び出されて、BGMの音量を変更する
    /// </summary>
    /// <param name="value">Sliderの値</param>
    public void SetBGMVolume(float value)
    {
        //　値を0~1の間に変換
        value = Mathf.Clamp01(value);
        // スライダーの値をデシベルに変換
        float decibel = 20f * Mathf.Log10(value);
        decibel = Mathf.Clamp(decibel, -80f, 0f);   

        // BGMという名前のAudioGroupのデシベルを変更
        _audioMixer.SetFloat("BGM", decibel);
    }

    /// <summary>
    /// SESliderの値が変更された時に呼び出されて、SEの音量を変更する
    /// </summary>
    /// <param name="value">Sliderの値</param>
    public void SetSEVolume(float value)
    {
        //　値を0~1の間に変換
        value = Mathf.Clamp01(value);
        // スライダーの値をデシベルに変換
        float decibel = 20f * Mathf.Log10(value);
        decibel = Mathf.Clamp(decibel, -80f, 0f);   

        // BGMという名前のAudioGroupのデシベルを変更
        _audioMixer.SetFloat("SE", decibel);
    }

    /// <summary>
    /// BGMのEnumで指定した曲を探してループプレイします
    /// </summary>
    /// <param name="bgm">enumのBGMにある変数</param>
    public void PlayBGM(BGM bgm)
    {
        // すでに同じBGMが流れていたら何もしない
        if(_currentBGM.HasValue && _currentBGM.Value == bgm) return;

        // すでに流れているBGMがあればそれを止める
        if(_currentBGMAudioSource != null && _currentBGMAudioSource.isPlaying)
        {
            _currentBGMAudioSource.Stop();
        }

        var audioSource = GetUnusedBGMAudioSource();
        if(audioSource == null)
        {
            Debug.LogError("AudioSourceが取得できませんでした");
            return;
        }
        audioSource.loop = true;                            // ループ再生をオンに
        audioSource.clip = _bgmData[(int)bgm]._bgmClip;     // AudioClip に再生するBGMを探して入れる
        audioSource.volume = _bgmData[(int)bgm]._bgmVolume; // AudioSource のボリュームをあらかじめ設定した値に変更
        audioSource.Play();                                 // 再生

        // 現在流れているbgmを記録
        _currentBGMAudioSource = audioSource;
        _currentBGM = bgm;
    }

    public void FadeInBGM(BGM bgm, float fadeTime)
    {
        // すでに同じbgmが流れていたら何もしない
        if (_currentBGM.HasValue && _currentBGM.Value == bgm) return;

        // すでに流れているbgmがあればフェードしながら消す
        if (_currentBGMAudioSource != null && _currentBGMAudioSource.isPlaying)
        {
            _currentBGMAudioSource.DOFade(0, fadeTime)
                .OnComplete(() => _currentBGMAudioSource.Stop());
        }

        var audioSource = GetUnusedBGMAudioSource();
        if(audioSource == null)
        {
            Debug.LogError("AudioSourceが取得できませんでした");
            return;
        }
        audioSource.loop = true;                            // ループ再生をオンに
        audioSource.clip = _bgmData[(int)bgm]._bgmClip;     // AudioClip に再生するBGMを探して入れる
        audioSource.volume = 0;                             // AudioSource のボリュームを0に設定
        audioSource.Play();                                 // 再生
        audioSource.DOFade(_bgmData[(int)bgm]._bgmVolume, fadeTime);    // ボリュームをフェードイン

        // 現在流れているbgmを記録
        _currentBGMAudioSource = audioSource;
        _currentBGM = bgm;
    }

    /// <summary>
    /// 現在再生されているBGMをフェードアウトさせます
    /// </summary>
    /// <param name="fadeTime">フェード時間<\param>
    public void FadeOutBGM(float fadeTime)
    {
        for(int i = 0; i < _bgmAudioSources.Count; i++)
        {
            if (_bgmAudioSources[i].isPlaying)
            {   // 再生されているBGMのVolumeをフェードアウトして、フェードし終わったら再生を止めます。
                _bgmAudioSources[i].DOFade(0, fadeTime)
                                    .OnComplete(() => _bgmAudioSources[i].Stop());
            }
        }
    }

    /// <summary>
    /// 現在再生されているBGMを止めます
    /// </summary>
    public void StopBGM()
    {
        for(int i = 0; i < _bgmAudioSources.Count; i++)
        {
            if (_bgmAudioSources[i].isPlaying)
            {
                _bgmAudioSources[i].Stop();
            }
        }
    }

    /// <summary>
    /// SEのEnumで指定した効果音を探してワンショットプレイします
    /// </summary>
    /// <param name="se">enumのSEにある変数</param>
    public void PlaySE(SE se)
    {
        var audioSource = GetUnusedSEAudioSource();
        if(audioSource == null)
        {
            Debug.LogError("AudioSourceが取得できませんでした");
            return;
        }
        audioSource.loop = false;
        audioSource.clip = _seData[(int)se]._seClip;
        audioSource.volume = _seData[(int)se]._seVolume;
        audioSource.Play();
    }
}
