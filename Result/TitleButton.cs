using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

public class TitleButton : MonoBehaviour
{
    [SerializeField] private SceneName _sceneName;
    [SerializeField] private Button _titleButton;

    void Start()
    {
        gameObject.SetActive(false);
    }

    public void OnTitleButtonClick()
    {   // フェードするならここに入れてください
        // SceneManager.LoadScene(_sceneName);
        FadeManager.Instance.FadeOut(_sceneName);
    }

    /// <summary>
    /// タイトルボタンの表示のアニメーションです
    /// </summary>
    public async UniTask TitleButtonAnimation()
    {
        _titleButton.gameObject.SetActive(true);
        _titleButton.image.color = new Color(1f, 1f, 1f, 1f);

        // await _titleButton.image.DOFade(1f, 1f)
        //         .SetEase(Ease.Linear);
    }
}
