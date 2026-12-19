using UnityEngine;

//作成者:杉山
//オプションデータの中のマイコン関係のデータのセーブ・ロードをするクラス

public partial class OptionDataSaveLoadManager
{
    public class MiconDataSaveLoad
    {
        const string _miconPortNumberKey = "MICON_PORT_NUMBER";

        //マイコンのポート番号をロードする(データが無かったらfalseを返す)
        public bool LoadMiconPortNumber(out int portNumber)
        {
            if (PlayerPrefs.HasKey(_miconPortNumberKey))
            {
                portNumber = PlayerPrefs.GetInt(_miconPortNumberKey, 0);
                return true;
            }
            portNumber = 0;
            return false;
        }

        //マイコンのポート番号をセーブする
        public void SaveMiconPortNumber(int portNumber)
        {
            PlayerPrefs.SetInt(_miconPortNumberKey, portNumber);
            PlayerPrefs.Save();
        }
    }
}
