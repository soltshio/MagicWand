using UnityEngine;

//作成者:杉山
//カーソル補正関係の設定

[CreateAssetMenu(fileName = "CursorAdjustConfig", menuName = "ScriptableObjects/Create CursorAdjustConfig")]
public class CursorAdjustConfig : ScriptableObject
{
    [Tooltip("測距中心位置の初期値(オプションのセーブデータが無かった場合の)")][SerializeField]
    Vector2 _defaultCenterM;

    [Tooltip("測距サイズの初期値(オプションのセーブデータが無かった場合の)")][SerializeField]
    Vector2 _defaultSizeM;

    [Tooltip("測距サイズ拡大率の初期値(オプションのセーブデータが無かった場合の)")][SerializeField]
    float _defaultSizeScale;

    public Vector2 DefaultCenterM { get { return _defaultCenterM; } }
    public Vector2 DefaultSizeM { get { return _defaultSizeM; } }
    public float DefaultSizeScale { get { return _defaultSizeScale; } }
}
