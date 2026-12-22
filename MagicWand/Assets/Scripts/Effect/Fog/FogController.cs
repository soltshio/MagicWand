using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//フォグを動かすコントローラー

public class FogController : MonoBehaviour
{
    [Header("初期設定")]
    [SerializeField] private bool _startFogEnabled = true;

    [Header("フォグの濃さ")]
    [SerializeField, Min(0f)] private float _enableDensity = 0.05f;
    [SerializeField, Min(0f)] private float _disableDensity = 0.001f;

    [Header("切り替え時間")]
    [SerializeField, Min(0f)] private float _enableDuration = 3f;
    [SerializeField, Min(0f)] private float _disableDuration = 2f;

    private readonly SingleTaskCancellation _cancellation = new();

    private void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;

        RenderSettings.fogDensity = _startFogEnabled ? _enableDensity : _disableDensity;
    }

    public async UniTask SwitchFogEnable(bool isEnable)
    {
        var token = _cancellation.CancelAndReCreateToken(this.GetCancellationTokenOnDestroy());

        float startDensity = RenderSettings.fogDensity;

        float targetDensity = isEnable ? _enableDensity : _disableDensity;

        float duration = isEnable ? _enableDuration : _disableDuration;

        if (duration <= 0f)//durationが0以下の場合は即座に切り替える
        {
            RenderSettings.fogDensity = targetDensity;
            return;
        }

        try
        {
            ProgressTimer progressTimer = new ProgressTimer(duration);

            while (!progressTimer.IsFinished)
            {
                progressTimer.Tick();
                float progress = progressTimer.CalcProgress();

                RenderSettings.fogDensity = Mathf.Lerp(startDensity,targetDensity,progress);

                await UniTask.Yield(PlayerLoopTiming.Update,cancellationToken:token);
            }

            RenderSettings.fogDensity = targetDensity;
        }
        catch (OperationCanceledException)
        {
            // 新しい処理が開始されたため終了
        }
    }

    private void OnDestroy()
    {
        _cancellation.Cancel();
    }
}