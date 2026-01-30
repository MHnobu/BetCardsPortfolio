using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    private List<PlayerData> _playerDatas = new List<PlayerData>();
    public static ResultManager Instance;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _playerDatas = new List<PlayerData>();

        // テスト用の仮データ
        List<PlayerData> data = new List<PlayerData>();
        PlayerData testData1 = new PlayerData
        {
            PlayerId = 0,
            Chip = 1000,
            CharaIndex = 1,
        };
        PlayerData testData2 = new PlayerData
        {
            PlayerId = 1,
            Chip = 2000,
            CharaIndex = 2,
        };
        PlayerData testData3 = new PlayerData
        {
            PlayerId = 2,
            Chip = 3000,
            CharaIndex = 3,
        };

        data.Add(testData1);
        data.Add(testData2);
        data.Add(testData3);

        SetResultData(data);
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
    public void SetResultData(List<PlayerData> data)
    {
        for(int i = 0; i < data.Count; i++)
        {
            _playerDatas.Add(data[i]);
        }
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
}
