using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//インゲームシーンのカーソル補正ステート

public class GamePhaseStateTypeCursorAdjust_InGameScene : GamePhaseStateTypeBase
{
    [SerializeField]
    MessageWindowPlayer _messageWindowPlayer;

    [Tooltip("カーソル補正開始前に言うセリフ")] [TextArea(2, 10)] [SerializeField]
    string[] _beforeStartCursorAdjustLineContents;

    [Tooltip("カーソル補正完了後に言うセリフ")] [TextArea(2, 10)] [SerializeField]
    string[] _afterFinishCursorAdjustLineContents;

    public override void OnEnter(GamePhaseStateMachine stateMachine)
    {
        CursorAdjustAsync(stateMachine).Forget();
    }

    public override void OnUpdate(GamePhaseStateMachine stateMachine)
    {

    }

    public override void OnExit(GamePhaseStateMachine stateMachine)
    {

    }

    async UniTask CursorAdjustAsync(GamePhaseStateMachine stateMachine)
    {
        var ct = this.GetCancellationTokenOnDestroy();

        //カーソル補正開始前にセリフを流す
        await _messageWindowPlayer.PlayTextAsync(ct, _beforeStartCursorAdjustLineContents);

        //カーソル補正を開始する
        Debug.Log("カーソル補正を行いました");

        //カーソル補正完了後にセリフを流す
        await _messageWindowPlayer.PlayTextAsync(ct, _afterFinishCursorAdjustLineContents);

        //オープニング(巨大生物の元に歩く)ステートに移行する
        stateMachine.ChangeState(EGamePhaseState.Opening_InGameScene);
    }
}