using UnityEngine;

//作成者:杉山
//オプションデータの中のカーソル補正関係のデータのセーブ・ロードをするクラス

public partial class OptionDataSaveLoadManager
{
    public class CursorAdjustDataSaveLoad
    {
        //測距中心位置
        const string _centerPositionXKey = "CURSOR_ADJUST_CENTER_POSITION_X";
        const string _centerPositionYKey = "CURSOR_ADJUST_CENTER_POSITION_Y";

        public bool LoadCursorAdjustCenterPosition(out Vector2 centerPosition)
        {
            if (PlayerPrefs.HasKey(_centerPositionXKey) && PlayerPrefs.HasKey(_centerPositionYKey))
            {
                float centerX = PlayerPrefs.GetFloat(_centerPositionXKey, 0.0f);
                float centerY = PlayerPrefs.GetFloat(_centerPositionYKey, 0.0f);
                centerPosition = new Vector2(centerX, centerY);
                return true;
            }

            centerPosition = Vector2.zero;
            return false;
        }

        public void SaveCursorAdjustCenterPosition(Vector2 centerPosition)
        {
            PlayerPrefs.SetFloat(_centerPositionXKey, centerPosition.x);
            PlayerPrefs.SetFloat(_centerPositionYKey, centerPosition.y);
            PlayerPrefs.Save();
        }



        //測距サイズ
        const string _sizeXKey = "CURSOR_ADJUST_SIZE_X";
        const string _sizeYKey = "CURSOR_ADJUST_SIZE_Y";

        public bool LoadCursorAdjustSize(out Vector2 size)
        {
            if (PlayerPrefs.HasKey(_sizeXKey) && PlayerPrefs.HasKey(_sizeYKey))
            {
                float sizeX = PlayerPrefs.GetFloat(_sizeXKey, 0.0f);
                float sizeY = PlayerPrefs.GetFloat(_sizeYKey, 0.0f);
                size = new Vector2(sizeX, sizeY);
                return true;
            }

            size = Vector2.zero;
            return false;
        }

        public void SaveCursorAdjustSize(Vector2 size)
        {
            PlayerPrefs.SetFloat(_sizeXKey, size.x);
            PlayerPrefs.SetFloat(_sizeYKey, size.y);
            PlayerPrefs.Save();
        }



        //測距サイズのスケール率
        const string _sizeScaleRateKey = "CURSOR_ADJUST_SIZE_SCALE_RATE";

        public bool LoadCursorAdjustSizeScaleRate(out float sizeScaleRate)
        {
            if (PlayerPrefs.HasKey(_sizeScaleRateKey))
            {
                sizeScaleRate = PlayerPrefs.GetFloat(_sizeScaleRateKey, 1.0f);
                return true;
            }

            sizeScaleRate = 0f;
            return false;
        }

        public void SaveCursorAdjustSizeScaleRate(float sizeScaleRate)
        {
            PlayerPrefs.SetFloat(_sizeScaleRateKey, sizeScaleRate);
            PlayerPrefs.Save();
        }
    }
}
