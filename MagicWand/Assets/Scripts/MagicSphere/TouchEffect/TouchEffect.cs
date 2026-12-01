using UnityEngine;

//作成者:杉山
//魔法球に触れたり、魔法選択をした時に出すエフェクト

public class TouchEffect : MonoBehaviour
{
    [SerializeField]
    ParticleSystem _touchParticleSystem;

    static readonly int _touchParticleColorID = Shader.PropertyToID("_EmissionColor");

    //初期化処理
    public void Initialize(Color particleColor,float lifeTime)
    {
        //寿命を設定
        Destroy(gameObject, lifeTime);

        //パーティクルの色を設定
        ParticleSystemRenderer particleRenderer = _touchParticleSystem.GetComponent<ParticleSystemRenderer>();
        Material particleMaterial = particleRenderer.material;
        particleMaterial.SetColor(_touchParticleColorID, particleColor);
    }
}
