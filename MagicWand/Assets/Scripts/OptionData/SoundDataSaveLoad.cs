using System.Collections.Generic;
using UnityEngine;

//作成者:杉山
//オプションデータの中の音関係のデータのセーブ・ロードをするクラス

public partial class OptionDataSaveLoadManager
{
    public class SoundDataSaveLoad
    {
        static readonly Dictionary<ESoundType, string> _soundTypeToKeyMap = new Dictionary<ESoundType, string>()
        {
            { ESoundType.Master,   "MASTER_VOLUME" },//マスター
            { ESoundType.SE,       "SE_VOLUME"},//SE
            { ESoundType.BGM,      "BGM_VOLUME"}//BGM
        };


        public bool LoadVolume(ESoundType soundType, out float volume)
        {
            if (!_soundTypeToKeyMap.TryGetValue(soundType, out var key))
            {
                Debug.LogWarning("音量の種類が不正です");
                volume = 1.0f;
                return false;
            }

            if (PlayerPrefs.HasKey(key))//音量データのロード成功
            {
                volume = PlayerPrefs.GetFloat(key, 1.0f);
                return true;
            }

            volume = 1.0f;
            return false;
        }

        public void SaveVolume(ESoundType soundType, float volume)
        {
            if (!_soundTypeToKeyMap.TryGetValue(soundType, out var key))
            {
                Debug.LogWarning("音量の種類が不正です");
                return;
            }

            PlayerPrefs.SetFloat(key, volume);
            PlayerPrefs.Save();
        }
    }
}
