using Unity.VisualScripting;
using UnityEngine;

//作成者:杉山
//魔法球をなぞった時のエフェクト

public class EffectOnTraceMagicSphere : MonoBehaviour
{
    [SerializeField]
    MagicCircleCastManager _magicCircleCastManager;

    [SerializeField]
    MagicCircleSelectManager _magicCircleSelectManager;

    [SerializeField]
    MagicList _magicList;

    [SerializeField]
    MagicSpheresList _magicSpheresList;

    [Header("パーティクルエフェクト関係")]

    [SerializeField]
    TouchEffect _touchEffectPrefab;

    [SerializeField]
    float _effectLifeTime = 2f;

    [Header("サウンドエフェクト関係")]

    [SerializeField]
    AudioSource _audioSource;

    [SerializeField]
    AudioClip _castSE;

    void OnEnable()
    {
        _magicCircleCastManager.OnTraceMagicSphere += CastEffect;
        _magicCircleSelectManager.OnSelectMagic += CastEffect;
    }

    void OnDisable()
    {
        _magicCircleCastManager.OnTraceMagicSphere -= CastEffect;
        _magicCircleSelectManager.OnSelectMagic -= CastEffect;
    }

    void CastEffect(EMagic magic,int touchedMagicSphereindex,int touchSphereCount)
    {
        _audioSource.PlayOneShot(_castSE);
        InstantiateEffect(magic, touchedMagicSphereindex);
    }

    void CastEffect(EMagic selectedMagic, int selectedSphereIndex)
    {
        _audioSource.PlayOneShot(_castSE);
        InstantiateEffect(selectedMagic, selectedSphereIndex);
    }

    void InstantiateEffect(EMagic magic,int sphereIndex)
    {
        //エフェクトを生成する場所を設定
        Vector3 position = _magicSpheresList.GetComponentFromMagicSphere<Transform>(sphereIndex).position;

        //魔法の種類に対応したエフェクトの色を取得
        var touchEffectProperty = _magicList.GetComponentFromMagic<TouchEffectProperty>(magic);

        //パーティクルを生成
        TouchEffect touchEffect = Instantiate(_touchEffectPrefab, position, Quaternion.identity);

        //魔法によってパーティクルの色を変える処理を追加予定
        touchEffect.Initialize(touchEffectProperty.TouchEffectEmissionColor, _effectLifeTime);
    }
}
