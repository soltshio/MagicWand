using UnityEngine;

//作成者:杉山
//魔法選択時の魔法球のエフェクト

public class SelectMagicSphereEffect : MonoBehaviour
{
    [SerializeField]
    MagicSphereMaterialController _magicSphereMaterialController;

    [SerializeField]
    HoverTouchedReceiver _hoverTouchReceiver;

    [SerializeField]
    AudioSource _hoverSE_AudioSource;

    [SerializeField]
    ParticleSystem _hoverParticleEffect;

    [SerializeField]
    MagicList _magicList;

    Material _hoverParticleMaterial;
    static readonly int _hoverParticleColorID = Shader.PropertyToID("_EmissionColor");

    //魔法の種類を設定(魔法の種類によってエフェクトの色などを変える)
    public void SetMagic(EMagic magic)
    {
        SetHoverEffectColor(magic);
    }

    //ホバーエフェクトの色を設定
    void SetHoverEffectColor(EMagic magic)
    {
        //ホバーエフェクトの色を取得
        var hoverEffectProperty = _magicList.GetComponentFromMagic<HoverEffectProperty>(magic);

        //色を設定
        _hoverParticleMaterial.SetColor(_hoverParticleColorID, hoverEffectProperty.HoverEffectEmissionColor);
    }



    void Awake()
    {
        GetHoverParticleEffectMaterial();
    }

    private void OnEnable()
    {
        //メソッドを登録
        _hoverTouchReceiver.OnTouchedEnter += OnTouchedEnter;
        _hoverTouchReceiver.OnTouchedExit += OnTouchedExit;

        //マークのゲージの表示度をリセットしておく
        _magicSphereMaterialController.SetInMarkGaugeFillAmount(0f);
    }

    private void OnDisable()
    {
        //メソッドの登録を解除
        _hoverTouchReceiver.OnTouchedEnter -= OnTouchedEnter;
        _hoverTouchReceiver.OnTouchedExit -= OnTouchedExit;

        _hoverSE_AudioSource.Stop();

        _hoverParticleEffect.Stop();
    }

    void Update()
    {
        UpdateMarkGaugeFillAmount();
    }

    void GetHoverParticleEffectMaterial()
    {
        ParticleSystemRenderer renderer = _hoverParticleEffect.GetComponent<ParticleSystemRenderer>();
        _hoverParticleMaterial = renderer.material;
    }

    //カーソルが_hoverTouchReceiverに触れている時のみ、選択の進捗度(どれだけ魔法球に触れ続けたか)をマークの表示度に反映する
    void UpdateMarkGaugeFillAmount()
    {
        if (!_hoverTouchReceiver.IsTouched) return;

        float progress = _hoverTouchReceiver.HoverProgress;

        _magicSphereMaterialController.SetInMarkGaugeFillAmount(progress);
    }

    //_hoverTouchReceiverにカーソルが触れ始めた時に呼ぶ
    void OnTouchedEnter()
    {
        _hoverSE_AudioSource.Play();

        _hoverParticleEffect.Play();
    }

    //_hoverTouchReceiverにカーソルが触れ始めた時に呼ぶ
    void OnTouchedExit()
    {
        _hoverSE_AudioSource.Stop();

        _hoverParticleEffect.Stop();

        //マークのゲージの表示度をリセットしておく
        _magicSphereMaterialController.SetInMarkGaugeFillAmount(0f);
    }
}
