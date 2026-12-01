using UnityEngine;

//作成者:杉山
//魔法球に触れた際に出るエフェクトのプロパティ

public class TouchEffectProperty : MonoBehaviour
{
    [SerializeField]
    [ColorUsage(true, true)]
    Color _touchEffectEmissionColor;

    public Color TouchEffectEmissionColor { get { return _touchEffectEmissionColor; } }//魔法球に触れた際に出るエフェクトの色
}
