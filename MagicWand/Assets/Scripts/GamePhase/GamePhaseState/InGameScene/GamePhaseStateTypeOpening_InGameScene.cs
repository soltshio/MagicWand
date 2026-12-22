using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//インゲームシーンのオープニング(巨大生物のところまで歩く時間)

public class GamePhaseStateTypeOpening_InGameScene : GamePhaseStateTypeBase
{
    [SerializeField]
    WalkCameraMovement _walkCameraMovement;

    [SerializeField]
    CinemachineCameraSwitcher _cinemachineCameraSwitcher;

    public override void OnEnter(GamePhaseStateMachine stateMachine)
    {
        WalkAsync(stateMachine).Forget();
    }

    public override void OnUpdate(GamePhaseStateMachine stateMachine)
    {

    }

    public override void OnExit(GamePhaseStateMachine stateMachine)
    {

    }

    async UniTask WalkAsync(GamePhaseStateMachine stateMachine)
    {
        _cinemachineCameraSwitcher.SwitchCamera(ECinemachineCameraType.WalkCamera);

        await _walkCameraMovement.StartWalkAsync();

        _cinemachineCameraSwitcher.SwitchCamera(ECinemachineCameraType.InGameDefaultCamera);

        stateMachine.ChangeState(EGamePhaseState.Tutorial_InGameScene);
    }
}
