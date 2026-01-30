using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using Cysharp.Threading.Tasks;

public class ScoreBoardManager : MonoBehaviour
{
    [SerializeField] private List<PersonalTexts> _personalTexts = new List<PersonalTexts>();
    [SerializeField] private TitleButton _titleButton;

    public void ScoreAnimations()
    {
        DoScoreBoardAnimation().Forget();
    }

    [Button]
    public async UniTask DoScoreBoardAnimation()
    {

        for(int i = _personalTexts.Count; i > 0; i--)
        {
            await _personalTexts[i - 1].RankAnimation();
            await WaitLittleSecond();
            await _personalTexts[i - 1].PointAnimation();
            await WaitLittleSecond();
            // await _personalTexts[i - 1].PlayerNameAnimation();
            // await WaitLittleSecond();
            await _personalTexts[i - 1].PlayerIconImageAnimation();
            await WaitLittleSecond();
        }
        await _titleButton.TitleButtonAnimation();
    }

    private async UniTask WaitLittleSecond()
    {
        await UniTask.Delay(250);
    }
}
