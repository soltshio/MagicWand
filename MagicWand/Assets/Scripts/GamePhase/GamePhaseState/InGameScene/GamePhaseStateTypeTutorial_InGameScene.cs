using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

//作成者:杉山
//インゲームシーンのチュートリアル

public class GamePhaseStateTypeTutorial_InGameScene : GamePhaseStateTypeBase
{
    [SerializeField]
    TutorialManager _tutorialManager;

    [SerializeField]
    float _waitDurationToStartTutorial = 0.5f;


    public override void OnEnter(GamePhaseStateMachine stateMachine)
    {
        TutorialAsync(this.GetCancellationTokenOnDestroy(), stateMachine).Forget();
    }

    public override void OnUpdate(GamePhaseStateMachine stateMachine)
    {

    }

    public override void OnExit(GamePhaseStateMachine stateMachine)
    {

    }

    async UniTask TutorialAsync(CancellationToken ct, GamePhaseStateMachine stateMachine)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(_waitDurationToStartTutorial), cancellationToken: ct);

        //チュートリアルを始める
        await _tutorialManager.PlayTutorialAsync();

        stateMachine.ChangeState(EGamePhaseState.Game_InGameScene);
    }
}
