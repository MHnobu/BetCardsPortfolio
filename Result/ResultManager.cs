using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class PlayerData
{
    //プレイヤーID
    private int _playerId = 0;
    public int PlayerId { get {return _playerId;} set {_playerId = value;}}

    //プレイヤーの所持金
    private int _chip = 0;
    public int Chip { get { return _chip;} set { _chip = value;}}
}


public class ResultManager : MonoBehaviour
{
    private List<PlayerData> _playerDatas = new List<PlayerData>();
    public static ResultManager Instance;

    private ScoreBoardManager _scoreBoardManager;

    private Action _resultAction;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _playerDatas = new List<PlayerData>();
    }

    void OnDestroy()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// リザルトの表示用にPlayerDataのリストを入れる用の関数です
    /// </summary>
    /// <param name="data">PlayerData型のリスト</param>
    public void SetResultData()
    {
        // ここでGameManagerから各プレイヤーのデータをもらってきてください
        // _playerDatas = GameManager.Instance.~~();
        SortDataRank();
    }

    /// <summary>
    /// PlayerDatasのチップの量で順位(index)を入れ替えます
    /// 1位 = 0, 2位 = 1, 3位 = 2,
    /// </summary>
    private void SortDataRank()
    {
        _playerDatas = _playerDatas.OrderByDescending(x => x.Chip) // OrderByDescending という関数で、指定した値で降順に並び替えれます
                        .ToList();
        ResultEvent();
        _scoreBoardManager.ScoreAnimations();
    }

    /// <summary>
    /// それぞれのPersonalTextsに取得したPlayerDataを与えます
    /// </summary>
    /// <param name="textPlace">テキスト群の場所</param>
    /// <returns>PlayerDataを返します</returns>
    public PlayerData GetResultData(int textPlace)
    {
        return _playerDatas[textPlace];
    }

    public void ResultEvent()
    {
        _resultAction?.Invoke();
    }

    public void ResisterResultAction(Action action)
    {
        _resultAction += action;
    }
}
