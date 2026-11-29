using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Playables;

//作成者:杉山
//巨大生物のステージ1の雨魔法に対してのリアクション

public class BigCreatureReactionTypeStage1_Rain : BigCreatureReactionTypeBase
{
    [SerializeField]
    PlayableDirector _rainReactionDirecter;

    [Tooltip("でかい生き物の土の量を変更する機能")] [SerializeField]
    ShifterBigCreatureSoilMaterial _shifterBigCreatureSoil;

    [SerializeField]
    AnimatorReference _bigCreatureAnimator;

    //巨大生物に固有の反応モーションをさせる
    public void PlayBigCreature_WaterReactionMotion()
    {
        _bigCreatureAnimator.Animator.SetTrigger(BigCreatureAnimatorProperty.WaterReactionTriggerName);
    }

    //巨大生物に二度寝のモーションをさせる
    //※今のところ、仮で固有の反応モーションと差し替え中なのでこの処理は呼ばれないようになっている
    public void PlayBigCreatureGoBackToSleepMotion()
    {
        _bigCreatureAnimator.Animator.SetTrigger(BigCreatureAnimatorProperty.GoBackToSleepTriggerName);
    }

    public void RemoveBigCreatureSoil()
    {
        _shifterBigCreatureSoil.RemoveSoil();
    }

    public override async UniTask TakeReactionAsync()
    {
        var ct = this.GetCancellationTokenOnDestroy();

        _rainReactionDirecter.Play();

        await _rainReactionDirecter.WaitForStoppedAsync(ct);
    }
}
