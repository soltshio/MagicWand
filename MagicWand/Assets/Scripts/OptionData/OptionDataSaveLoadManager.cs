using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

//作成者:杉山
//オプションデータのセーブ・ロードをするクラス

public partial class OptionDataSaveLoadManager : MonoBehaviour
{
    const float _getInstanceTimeoutSeconds = 5.0f;//インスタンスの取得を待つ最大時間(秒)

    //インスタンスの取得
    //インスタンスを取得する(まだ生成されていなかった場合待ってから取得する)
    public static async UniTask<OptionDataSaveLoadManager> GetInstanceAsync(CancellationToken ct)
    {
        if (Instance != null) return Instance;

        await UniTask.WaitUntil(() => Instance != null, cancellationToken: ct).Timeout(TimeSpan.FromSeconds(_getInstanceTimeoutSeconds));

        return Instance;
    }


    //＝＝＝＝＝＝＝＝＝＝
    //マイコンのポート番号
    //＝＝＝＝＝＝＝＝＝＝
    const string MiconPortNumberKey = "MICON_PORT_NUMBER";

    //マイコンのポート番号をロードする(データが無かったらfalseを返す)
    public bool LoadMiconPortNumber(out int portNumber)
    {
        if(PlayerPrefs.HasKey(MiconPortNumberKey))
        {
            portNumber = PlayerPrefs.GetInt(MiconPortNumberKey, 0);
            return true;
        }

        portNumber = 0;
        return false;
    }

    //マイコンのポート番号をセーブする
    public void SaveMiconPortNumber(int portNumber)
    {
        PlayerPrefs.SetInt(MiconPortNumberKey, portNumber);
        PlayerPrefs.Save();
    }




    




    //シングルトン関係の処理
    public static OptionDataSaveLoadManager Instance
    {
        get;
        private set;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
