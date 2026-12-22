using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//インゲームシーンのオープニング(巨大生物のところまで歩く時間)

public class GamePhaseStateTypeOpening_InGameScene : GamePhaseStateTypeBase
{

    [SerializeField]
    MessageWindowPlayer _messageWindowPlayer;

    [SerializeField]
    WalkCameraMovement _walkCameraMovement;

    [SerializeField]
    CinemachineCameraSwitcher _cinemachineCameraSwitcher;

    [SerializeField]
    AudioSource _walkAudioSource;

    [SerializeField]
    FogController _fogController;

    [TextArea(2, 10)] [SerializeField]
    string[] _beforeWalkLineContents;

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
        var ct = this.GetCancellationTokenOnDestroy();

        //歩く前におじいさんがセリフを話す
        await _messageWindowPlayer.PlayTextAsync(ct, _beforeWalkLineContents);

        //歩き始め
        _cinemachineCameraSwitcher.SwitchCamera(ECinemachineCameraType.WalkCamera);
        _walkAudioSource.Play();

        await _walkCameraMovement.StartWalkAsync();

        //歩くのをストップ
        _cinemachineCameraSwitcher.SwitchCamera(ECinemachineCameraType.InGameDefaultCamera);
        _walkAudioSource.Stop();

        //霧が晴れる
        _fogController.SwitchFogEnable(false).Forget();

        stateMachine.ChangeState(EGamePhaseState.Tutorial_InGameScene);
    }
}
