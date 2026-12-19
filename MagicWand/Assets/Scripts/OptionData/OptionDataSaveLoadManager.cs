using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

//作成者:杉山
//オプションデータのセーブ・ロードをするクラス

public partial class OptionDataSaveLoadManager : MonoBehaviour
{
    const float _getInstanceTimeoutSeconds = 5.0f;//インスタンスの取得を待つ最大時間(秒)

    public static OptionDataSaveLoadManager Instance
    {
        get;
        private set;
    }

    //各データ管理クラス
    public MiconDataSaveLoad MiconDataSaveLoadInstance { get; private set; }
    public SoundDataSaveLoad SoundDataSaveLoadInstance { get; private set; }
    public CursorAdjustDataSaveLoad CursorAdjustDataSaveLoadInstance { get; private set; }

    //インスタンスの取得
    //インスタンスを取得する(まだ生成されていなかった場合待ってから取得する)
    public static async UniTask<OptionDataSaveLoadManager> GetInstanceAsync(CancellationToken ct)
    {
        if (Instance != null) return Instance;

        await UniTask.WaitUntil(() => Instance != null, cancellationToken: ct).Timeout(TimeSpan.FromSeconds(_getInstanceTimeoutSeconds));

        return Instance;
    }
   

    void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        //各データ管理クラスのインスタンスを生成
        MiconDataSaveLoadInstance = new MiconDataSaveLoad();
        SoundDataSaveLoadInstance = new SoundDataSaveLoad();
        CursorAdjustDataSaveLoadInstance = new CursorAdjustDataSaveLoad();
    }
}
