using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

//作成者:杉山
//魔法陣の描いた線を描画する

public class MagicSphereTrail : MonoBehaviour
{
    [SerializeField]
    LineRenderer _lineRenderer;

    [SerializeField]
    Animator _lineAnimator;

    [Tooltip("魔法陣が表示されているときの線のタイリングの値")] [SerializeField]
    float _activeLineTilling = 1f;

    [Tooltip("魔法陣が非表示になっているときの線のタイリングの値")] [SerializeField]
    float _hideLineTilling = 101f;

    private List<Vector3> points = new List<Vector3>();

    Material _lineMat;

    SingleTaskCancellation _hideSingleTaskCancellation = new SingleTaskCancellation();

    static readonly int _lineTilling_1_ID = Shader.PropertyToID("_LineTilling1");
    static readonly int _lineTilling_2_ID = Shader.PropertyToID("_LineTilling2");

    void Awake()
    {
        _lineMat = _lineRenderer.material;
    }

    void Start()
    {
        ResetTrail();
    }

    public void Add(Vector3 pointLocalPos)
    {
        points.Add(pointLocalPos);

        _lineRenderer.positionCount = points.Count;
        _lineRenderer.SetPositions(points.ToArray());
    }

    public void ResetTrail()
    {
        points.Clear();

        _lineRenderer.positionCount = 0;
    }

    //魔法陣の線を詠唱状態の色にする
    public void StartCast(EMagic magic)
    {
        if (!MagicSphereTrailAnimatorProperty.TryGetMagicCastTriggerName(magic, out string triggerName)) return;
        _lineAnimator.SetTrigger(triggerName);

        _lineMat.SetFloat(_lineTilling_1_ID, _activeLineTilling);
        _lineMat.SetFloat(_lineTilling_2_ID, _activeLineTilling);
    }

    //魔法陣の線を発動状態の色にする
    public void SetInvoke(EMagic magic)
    {
        if (!MagicSphereTrailAnimatorProperty.TryGetMagicInvokeTriggerName(magic, out string triggerName)) return;
        _lineAnimator.SetTrigger(triggerName);
    }

    public async UniTask HideAsync(float fadeDuration)
    {
        var ct = _hideSingleTaskCancellation.CancelAndReCreateToken(this.GetCancellationTokenOnDestroy());

        List<UniTask> runningTasks = new();

        runningTasks.Add(_lineMat.DOFloat(_hideLineTilling, _lineTilling_1_ID, fadeDuration).WithCancellation(ct));
        runningTasks.Add(_lineMat.DOFloat(_hideLineTilling, _lineTilling_2_ID, fadeDuration).WithCancellation(ct));

        await UniTask.WhenAll(runningTasks);
    }
}
