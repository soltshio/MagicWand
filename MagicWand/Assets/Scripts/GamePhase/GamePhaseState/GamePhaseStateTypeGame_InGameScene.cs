using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

//作成者:杉山
//インゲームシーンのゲーム中

public class GamePhaseStateTypeGame_InGameScene : GamePhaseStateTypeBase
{
    [SerializeField]
    CastPatternManager _castPatternManager;

    [SerializeField]
    MagicCircleManager _magicCircleManager;

    [SerializeField]
    BigCreatureSleepPlayer _bigCreatureSleepPlayer;

    [SerializeField]
    float _delayDuration=0.5f;

    public override void OnEnter(GamePhaseStateMachine stateMachine)
    {
        GameStateAsync(stateMachine,this.GetCancellationTokenOnDestroy()).Forget();
    }

    public override void OnUpdate(GamePhaseStateMachine stateMachine)
    {
        
    }

    public override void OnExit(GamePhaseStateMachine stateMachine)
    {
        
    }

    async UniTask GameStateAsync(GamePhaseStateMachine stateMachine,CancellationToken ct)
    {
        _bigCreatureSleepPlayer.Play();

        while (true)
        {
            bool isWakeUp = await _magicCircleManager.InvokeMagicAsync(_castPatternManager, ct);

            //一応少しだけ待つ
            await UniTask.Delay(TimeSpan.FromSeconds(_delayDuration), cancellationToken: ct);

            //でか生物がどいたらゲーム終了
            if (isWakeUp) break;
        }

        stateMachine.ChangeState(EGamePhaseState.Finish);
    }
}
