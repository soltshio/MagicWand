using UnityEngine;

//作成者:杉山
//ホバー選択時のエフェクトのプロパティ

public class HoverEffectProperty : MonoBehaviour
{
    [SerializeField]
    [ColorUsage(true, true)]
    Color _hoverEffectEmissionColor;

    public Color HoverEffectEmissionColor { get { return _hoverEffectEmissionColor; } }//ホバーエフェクトの色
}
