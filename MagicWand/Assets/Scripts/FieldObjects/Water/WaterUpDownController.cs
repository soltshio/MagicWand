using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

//作成者:杉山
//水の上げ下げを制御するクラス

public class WaterUpDownController : MonoBehaviour
{
    [SerializeField]
    Animator _waterAnimator;

    [SerializeField]
    float _waitDurationToDeactivateFromStartDown;

    SingleTaskCancellation _singleTaskCancellation = new SingleTaskCancellation();

    void Start()
    {
        _waterAnimator.gameObject.SetActive(false);
    }

    public void Up()
    {
        _singleTaskCancellation.Cancel();
        _waterAnimator.gameObject.SetActive(true);
    }

    public void Down()
    {
        var ct = _singleTaskCancellation.CancelAndReCreateToken(this.GetCancellationTokenOnDestroy());
        DeactiveFromDownAsync(ct).Forget();
    }

    async UniTask DeactiveFromDownAsync(CancellationToken ct)
    {
        await UniTask.Delay(System.TimeSpan.FromSeconds(_waitDurationToDeactivateFromStartDown), cancellationToken: ct);

        _waterAnimator.gameObject.SetActive(false);
    }
}
