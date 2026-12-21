using UnityEngine;

//作成者:杉山
//カーソル補正開始時の測距レーザーの初期化処理を行う

[System.Serializable]
public class HokuyoSettingInitter_CursorAdjust
{
    [SerializeField]
    CursorAdjustConfig _cursorAdjustConfig;

    OptionDataSaveLoadManager _optionDataSaveLoadManager;
    HokuyoDataTransmitter _hokuyoDataTransmitter;

    public void Initialize(HokuyoDataTransmitter hokuyoDataTransmitter, OptionDataSaveLoadManager optionDataSaveLoadManager)
    {
        _hokuyoDataTransmitter = hokuyoDataTransmitter;
        _optionDataSaveLoadManager = optionDataSaveLoadManager;
    }

    public void InitHokuyoSetting()
    {
        if(_hokuyoDataTransmitter == null) return;

        //中心の値の初期化
        if (_optionDataSaveLoadManager != null && _optionDataSaveLoadManager.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustCenterPosition(out var centerPosition))
        {
            _hokuyoDataTransmitter.SendCenterM(centerPosition);

        }
        else
        {
            _hokuyoDataTransmitter.SendCenterM(_cursorAdjustConfig.DefaultCenterM);
        }


        //サイズの値の初期化
        if (_optionDataSaveLoadManager != null && _optionDataSaveLoadManager.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSize(out var size))
        {
            _hokuyoDataTransmitter.SendSizeM(size);
        }
        else
        {
            _hokuyoDataTransmitter.SendSizeM(_cursorAdjustConfig.DefaultSizeM);
        }


        //サイズスケールの値の初期化
        if (_optionDataSaveLoadManager != null && _optionDataSaveLoadManager.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSizeScale(out var sizeScale))
        {
            _hokuyoDataTransmitter.SendSizeScale(sizeScale);
        }
        else
        {
            _hokuyoDataTransmitter.SendSizeScale(_cursorAdjustConfig.DefaultSizeScale);
        }
    }
}
