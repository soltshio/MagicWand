using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

//作成者:杉山
//雨魔法の内容

public class MagicContentTypeRain : MagicContentTypeBase
{
    [SerializeField]
    GroundDryController _groundDryController;

    [SerializeField]
    BigCreatureReactionManager _bigCreature;

    [SerializeField]
    WaitUntilAllFinishTasksEventDirecter _rainEffectDirecter;

    [SerializeField]
    ParticleSystem _rainParticle;

    [SerializeField]
    WaterUpDownController _waterUpDownController;

    [Tooltip("雨の効果音が入ったAudioSource")] [SerializeField]
    AudioSource _audioRainSource;

    SendManager _sendManagerInstance;

    async void Start()
    {
        await UniTask.WaitUntil(() => SendManager.Instance != null, cancellationToken: this.GetCancellationTokenOnDestroy());

        _sendManagerInstance = SendManager.Instance;
    }
    public void SetGroundWet()
    {
        _rainEffectDirecter.AddTasks(_groundDryController.SetGroundWetAsync());
    }


    public void StartRaining()
    {
        _rainParticle.Play();
        _audioRainSource.Play();
    }

    public void StopRaining()
    {
        _rainParticle.Stop();
        _audioRainSource.Stop();
    }

    //水位を変化させる
    //水位を上げる
    public void UpWater()
    {
        _waterUpDownController.Up();
    }

    //水位を下げる
    public void DownWater()
    {
        _waterUpDownController.Down();
    }


    //SignalReceiverであるタイミングで一度タイムラインを一時停止させる(他のオブジェクトへの影響処理が終わればまた再生させる)
    public void PauseTimelineForAffectFieldObjects()
    {
        _rainEffectDirecter.PauseUntilAllFinishTasksAsync().Forget();
    }

    public void AffectToBigCreature()
    {
        //でか生物に魔法を当てる
        _rainEffectDirecter.AddTasks(_bigCreature.TakeMagicAsync(EMagic.Rain));
    }

    //水の効果音を鳴らすようマイコンに指示を送る
    public void SendPlayWaterSoundCommandToMicon()
    {
        if(_sendManagerInstance == null) return;
        _sendManagerInstance.AddMessage(EMiconCommand.InvokeWater_PlaySound);
    }

    //水のステートを終わるようマイコンに指示を送る
    public void SendFinishWaterCommandToMicon()
    {
        if(_sendManagerInstance == null) return;
        _sendManagerInstance.AddMessage(EMiconCommand.FinishWater);
    }

    public override async UniTask ActivateAsync(CancellationToken ct)
    {
        _rainEffectDirecter.ClearTasks();

        await _rainEffectDirecter.StartPlayingAndWaitUntilFinishPlayingAsync(ct);
    }
}
