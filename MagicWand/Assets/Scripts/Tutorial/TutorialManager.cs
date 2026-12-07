using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

//作成者:杉山
//チュートリアルのマネージャー
//TODO:チュートリアル内容の実装

public class TutorialManager : MonoBehaviour
{
    [SerializeField]
    Canvas _tutorialCanvas;

    [SerializeField]
    TutorialTextPlayer _tutorialTextPlayer;

    [Tooltip("チュートリアル用の魔法詠唱パターン")] [SerializeField]
    CastPatternManager _castPatternForTutorialManager;

    [SerializeField]
    MagicCircleManager _magicCircleManager;

    [SerializeField]
    BigCreatureSleepPlayer _bigCreatureSleepPlayer;

    [Tooltip("魔法が発動した後に次のセリフが流れるまで待つ時間")] [SerializeField]
    float _delayDuration = 2f;

    [TextArea(2, 10)]
    [SerializeField]
    string[] _lineContents;

    [TextArea(2, 10)] [SerializeField]
    string[] _startLineContents;

    [TextArea(2, 10)] [SerializeField]
    string[] _finishLineContents;

    SingleTaskCancellation _singleTaskCancellation = new();

    public async UniTask PlayTutorialAsync()
    {
        try
        {
            _tutorialCanvas.enabled = true;//チュートリアル関係のUIを表示

            var ct = _singleTaskCancellation.CancelAndReCreateToken(this.GetCancellationTokenOnDestroy());

            //チュートリアル開始のセリフを流す
            await _tutorialTextPlayer.PlayTextAsync(ct, _startLineContents);

            //杖を振って、魔法を発動させるまでのチュートリアルを開始(これが行われている間はスキップ不可にする)
            await CastMagicTutorialAsync(ct);

            //チュートリアル終了のセリフを流す
            await _tutorialTextPlayer.PlayTextAsync(ct, _finishLineContents);
        }
        catch (OperationCanceledException)
        {
            //発生した例外をSkip()によるものとして扱い終了する(そうすることによって呼び出し元の方で例外が発生してその後の処理がされなくなるということを防ぐ)
        }
        finally
        {
            //チュートリアル用のUIを非表示にする
            if (_tutorialCanvas != null) _tutorialCanvas.enabled = false;
        }
    }

    async UniTask CastMagicTutorialAsync(CancellationToken ct)
    {
        _tutorialCanvas.enabled = false;

        _bigCreatureSleepPlayer.Play();


        await _magicCircleManager.InvokeMagicAsync(_castPatternForTutorialManager, ct);

        //少しだけ待ってからセリフを流すのを再開
        await UniTask.Delay(TimeSpan.FromSeconds(_delayDuration), cancellationToken: ct);

        //巨大生物の睡眠演出を止める
        _bigCreatureSleepPlayer.Stop();

        _tutorialCanvas.enabled = true;
    }

    public void Skip()
    {
        _singleTaskCancellation.Cancel();
    }

    void Start()
    {
        _tutorialCanvas.enabled = false;
    }
}
