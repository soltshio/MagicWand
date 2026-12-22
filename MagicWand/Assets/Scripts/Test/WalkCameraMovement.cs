
using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//歩くカメラの動き

public class WalkCameraMovement : MonoBehaviour
{
    [SerializeField]
    Transform _start;

    [SerializeField]
    Transform _end;

    [SerializeField]
    float _moveDuration = 5.0f;

    [Header("上下の揺れ幅")]
    [SerializeField] private float _amplitude = 0.04f;

    [Header("揺れる速さ")]
    [SerializeField] private float _frequency = 2.0f;
    private float _timer;

    bool _isMoving = false;

    public async UniTask StartWalkAsync()
    {
        if(_isMoving) return;

        _isMoving = true;

        transform.position = _start.position;

        ProgressTimer progressTimer = new ProgressTimer(_moveDuration);

        while (!progressTimer.IsFinished)
        {
            progressTimer.Tick();
            float progress = progressTimer.CalcProgress();

            Vector3 currentPosition = Vector3.Lerp(_start.position, _end.position, progress);
            currentPosition = CameraBob(currentPosition);

            transform.position = currentPosition;

            await UniTask.Yield(PlayerLoopTiming.Update,cancellationToken:this.GetCancellationTokenOnDestroy());
        }

        transform.position = _end.position;

        _isMoving = false;
    }

    Vector3 CameraBob(Vector3 currentPosition)
    {
        _timer += Time.deltaTime;

        float y = Mathf.Sin(_timer * _frequency * Mathf.PI * 2f) * _amplitude;

        currentPosition.y += y;

        return currentPosition;
    }
}
