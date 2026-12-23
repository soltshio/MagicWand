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

    [Header("フォグの距離設定")]
    [SerializeField, Min(0f)] private float _enableStartDistance = 0f;
    [SerializeField, Min(0f)] private float _enableEndDistance = 50f;
    [SerializeField, Min(0f)] private float _disableStartDistance = 1000f;
    [SerializeField, Min(0f)] private float _disableEndDistance = 2000f;

    [Header("切り替え時間")]
    [SerializeField, Min(0f)] private float _enableDuration = 3f;
    [SerializeField, Min(0f)] private float _disableDuration = 2f;

    private readonly SingleTaskCancellation _cancellation = new();

    private void Start()
    {
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;

        RenderSettings.fogStartDistance = _startFogEnabled ? _enableStartDistance : _disableStartDistance;
        RenderSettings.fogEndDistance = _startFogEnabled ? _enableEndDistance : _disableEndDistance;
    }

    public async UniTask SwitchFogEnable(bool isEnable)
    {
        var token = _cancellation.CancelAndReCreateToken(this.GetCancellationTokenOnDestroy());

        float startStartDistance = RenderSettings.fogStartDistance;
        float startEndDistance = RenderSettings.fogEndDistance;

        float targetStartDistance = isEnable ? _enableStartDistance : _disableStartDistance;
        float targetEndDistance = isEnable ? _enableEndDistance : _disableEndDistance;

        float duration = isEnable ? _enableDuration : _disableDuration;

        if (duration <= 0f)//durationが0以下の場合は即座に切り替える
        {
            RenderSettings.fogStartDistance = targetStartDistance;
            RenderSettings.fogEndDistance = targetEndDistance;
            return;
        }

        try
        {
            ProgressTimer progressTimer = new ProgressTimer(duration);

            while (!progressTimer.IsFinished)
            {
                token.ThrowIfCancellationRequested();

                progressTimer.Tick();
                float progress = progressTimer.CalcProgress();

                RenderSettings.fogStartDistance = Mathf.Lerp(startStartDistance, targetStartDistance, progress);
                RenderSettings.fogEndDistance = Mathf.Lerp(startEndDistance, targetEndDistance, progress);

                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
            }

            RenderSettings.fogStartDistance = targetStartDistance;
            RenderSettings.fogEndDistance = targetEndDistance;
        }
        catch (System.OperationCanceledException)
        {
            // 新しい処理が開始されたため終了
        }
    }

    private void OnDestroy()
    {
        _cancellation.Cancel();
    }
}
