using Cysharp.Threading.Tasks;
using System.Collections.Generic;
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

    private List<Vector3> points = new List<Vector3>();

    Material _lineMat;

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
    }

    //魔法陣の線を発動状態の色にする
    public void SetInvoke(EMagic magic)
    {
        if (!MagicSphereTrailAnimatorProperty.TryGetMagicInvokeTriggerName(magic, out string triggerName)) return;
        _lineAnimator.SetTrigger(triggerName);
    }

    public void Hide()
    {
        _lineAnimator.SetTrigger(MagicSphereTrailAnimatorProperty.HideTriggerName);
    }
}
