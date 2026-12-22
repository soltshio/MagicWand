using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

//作成者:杉山
//インゲームシーンの一番最初に呼ばれるステート

public class GamePhaseStateTypeStart_InGameScene : GamePhaseStateTypeBase
{
    [SerializeField]
    FadeInOutPanel _fadeInOutPanel;

    [SerializeField]
    EGamePhaseState _nextState;

    public override void OnEnter(GamePhaseStateMachine stateMachine)
    {
        ChangeNextStateAsync(this.GetCancellationTokenOnDestroy(), stateMachine).Forget();
    }

    public override void OnUpdate(GamePhaseStateMachine stateMachine)
    {
        
    }

    public override void OnExit(GamePhaseStateMachine stateMachine)
    {
       
    }

    async UniTask ChangeNextStateAsync(CancellationToken ct, GamePhaseStateMachine stateMachine)
    {
        _fadeInOutPanel.FadeTrigger(FadeInOutPanel.FadeEType.FadeIn);

        //フェードインが完了するまで待つ
        await UniTask.WaitUntil(() => (_fadeInOutPanel.FadeState == FadeInOutEState.CompleteFadeIn), cancellationToken: ct);

        stateMachine.ChangeState(_nextState);
    }
}
