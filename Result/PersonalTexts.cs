using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;

public class PersonalTexts : MonoBehaviour
{
    // 順位のテキスト
    [SerializeField] private Image _rankImage;
    // ポイントのテキスト
    [SerializeField] private TextMeshProUGUI _pointText;
    // プレイヤーの名前テキスト Player1とか,npc1 みたいな
    [SerializeField] private TextMeshProUGUI _playerNameText;
    // プレイヤーのキャラクターイメージ
    [SerializeField] private Image _playerCharacterImage;
    // プレイヤーイメージの背景
    [SerializeField] private Image _playerCharacterBackGround;
    // キャラクターのスプライト達
    [SerializeField] private List<Sprite> _characterImages = new List<Sprite>();
    // キャラクター背景のスプライト達
    [SerializeField] private List<Sprite> _characterBackGrounds = new List<Sprite>();
    // このテキスト群が上から何番目のものか
    [SerializeField] private int _textNum;

    [SerializeField,Label("プレイヤー名"), Foldout("アニメーションのサイズ")] 
    private float _maxPlayerNameTextScale;
    [SerializeField, Label("順位"), Foldout("アニメーションのサイズ")] 
    private float _maxRankTextScale;
    [SerializeField, Label("ポイント"), Foldout("アニメーションのサイズ")] 
    private float _maxPointTextScale;

    [Foldout("アニメーション速度")]
    [SerializeField, Label("ポイント")] 
    private float _pointAnimDuration = 0.25f;
    [Foldout("アニメーション速度")]
    [SerializeField, Label("順位")] 
    private float _rankAnimDuration = 0.25f;
    [Foldout("アニメーション速度")]
    [SerializeField, Label("プレイヤー名")]
    private float _playerNameAnimDuration = 0.25f;
    [Foldout("アニメーション速度")]
    [SerializeField, Label("プレイヤーアイコン")]
    private float _playerCharacterImageAnimDuration = 0.5f;

    private PlayerData _data;

    private float _minRankTextScale;
    private float _minPointTextScale;
    private float _minPlayerNameTextScale;

    private void Start()
    {
        // 自分が表示する順位のPlayerDataを取得
        // _data = ResultManager.Instance.GetResultData(_textNum);
        ResultManager.Instance.ResisterResultAction(() =>  _data = ResultManager.Instance.GetResultData(_textNum));

        // シーン遷移後に見えなくなるように
        _rankImage.gameObject.SetActive(false);
        _pointText.gameObject.SetActive(false);
        _playerNameText.gameObject.SetActive(false);
        _playerCharacterBackGround.gameObject.SetActive(false);

        // スコアボードテキストのスケールの初期値保存
        _minRankTextScale = _rankImage.transform.localScale.x;
        _minPointTextScale = _pointText.transform.localScale.x;
        _minPlayerNameTextScale = _playerNameText.transform.localScale.x;

    }

    private void ChangeTexts()
    {
        _pointText.text = $"{_data.Chip}Pt";
        _playerNameText.text = $"Player{_textNum + 1}";
    }

    /// <summary>
    /// 順位テキストのアニメーション
    /// </summary>
    public async UniTask RankAnimation()
    {
        _rankImage.transform.localScale = new Vector3(_maxRankTextScale, _maxRankTextScale, _maxRankTextScale);
        _rankImage.gameObject.SetActive(true);

         await _rankImage.transform.DOScale(_minRankTextScale, _rankAnimDuration)
                 .SetEase(Ease.Linear);
    }

    /// <summary>
    /// ポイントのアニメーション
    /// </summary>
    public async UniTask PointAnimation()
    {
        _pointText.text = $"{FontConverter.CharConversion(_data.Chip.ToString())}";

        _pointText.transform.localScale = new Vector3(_maxPointTextScale, _maxPointTextScale, _maxPointTextScale);
        _pointText.gameObject.SetActive(true);

        await _pointText.transform.DOScale(_minPointTextScale, _pointAnimDuration)
                .SetEase(Ease.Linear);

    }

    /// <summary>
    /// プレイヤーの名前のテキストアニメーション
    /// </summary>
    public async UniTask PlayerNameAnimation()
    {
        _playerNameText.text = $"P{FontConverter.CharConversion((_data.PlayerId + 1).ToString())}";

        _playerNameText.transform.localScale = new Vector3(_maxPlayerNameTextScale, _maxPlayerNameTextScale, _maxPlayerNameTextScale);
        _playerNameText.gameObject.SetActive(true);

        await _playerNameText.transform.DOScale(_minPlayerNameTextScale, _playerNameAnimDuration)
                .SetEase(Ease.Linear);
    }

    /// <summary>
    /// プレイヤーのアイコンのイメージアニメーション
    /// </summary>
    public async UniTask PlayerIconImageAnimation()
    {
        _playerCharacterImage.sprite = _characterImages[_data.PlayerId];
        _playerCharacterBackGround.sprite = _characterBackGrounds[_data.PlayerId];

        // _playerCharacterImage.color = new Color(1f, 1f, 1f, 0f);
        _playerCharacterBackGround.color = new Color(1f, 1f, 1f, 0f);
        _playerCharacterImage.color = new Color(1f, 1f, 1f, 0f);
        _playerCharacterBackGround.gameObject.SetActive(true);

        var sequence = DOTween.Sequence();
        await sequence.Append(_playerCharacterBackGround.DOFade(1, _playerCharacterImageAnimDuration))
                        .Append(_playerCharacterImage.DOFade(1, _playerCharacterImageAnimDuration));
    }
}
