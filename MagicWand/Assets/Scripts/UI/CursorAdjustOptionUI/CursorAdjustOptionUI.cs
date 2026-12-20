using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//カーソル補正のオプションUI

public class CursorAdjustOptionUI : MonoBehaviour
{
    [SerializeField]
    ValueInputField _centerXInputField;

    [SerializeField]
    ValueInputField _centerYInputField;

    [SerializeField]
    ValueInputField _sizeXInputField;

    [SerializeField]
    ValueInputField _sizeYInputField;

    [SerializeField]
    ValueInputField _sizeScaleInputField;

    [SerializeField]
    CursorAdjustConfig _cursorAdjustConfig;

    OptionDataSaveLoadManager _optionDataSaveLoadManagerInstance;

    //☆入力受け取り
    //中心Xへの入力
    public void OnInputtedCenterX(float newCenterX)
    {
        if(_optionDataSaveLoadManagerInstance == null) return;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustCenterPosition(out Vector2 newCenter);
        newCenter.x = newCenterX;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.SaveCursorAdjustCenterPosition(newCenter);
    }

    //中心Yへの入力
    public void OnInputtedCenterY(float newCenterY)
    {
        if (_optionDataSaveLoadManagerInstance == null) return;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustCenterPosition(out Vector2 newCenter);
        newCenter.y = newCenterY;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.SaveCursorAdjustCenterPosition(newCenter);
    }

    //サイズXへの入力
    public void OnInputtedSizeX(float newSizeX)
    {
        if (_optionDataSaveLoadManagerInstance == null) return;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSize(out Vector2 newSize);
        newSize.x = newSizeX;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.SaveCursorAdjustSize(newSize);
    }

    //サイズYへの入力
    public void OnInputtedSizeY(float newSizeY)
    {
        if (_optionDataSaveLoadManagerInstance == null) return;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSize(out Vector2 newSize);
        newSize.y = newSizeY;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.SaveCursorAdjustSize(newSize);
    }

    //SizeScaleへの入力
    public void OnInputtedSizeScale(float sizeScale)
    {
        if (_optionDataSaveLoadManagerInstance == null) return;

        _optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.SaveCursorAdjustSizeScale(sizeScale);
    }



    //☆選択終了時にInputFieldへの現在のオプションの値の反映
    //中心XのInputFieldへの現在のオプションの値の反映
    public void SetCurrentCenterXToInputField()
    {
        if (_optionDataSaveLoadManagerInstance == null) return;


        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustCenterPosition(out Vector2 centerPosition))
        {
            _centerXInputField.SetInputFieldText(centerPosition.x);
        }
        else
        {
            _centerXInputField.SetInputFieldText(_cursorAdjustConfig.DefaultCenterM.x);
        }
    }

    //中心YのInputFieldへの現在のオプションの値の反映
    public void SetCurrentCenterYToInputField()
    {
        if (_optionDataSaveLoadManagerInstance == null) return;


        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustCenterPosition(out Vector2 centerPosition))
        {
            _centerYInputField.SetInputFieldText(centerPosition.y);
        }
        else
        {
            _centerYInputField.SetInputFieldText(_cursorAdjustConfig.DefaultCenterM.y);
        }
    }

    //サイズXのInputFieldへの現在のオプションの値の反映
    public void SetCurrentSizeXToInputField()
    {
        if (_optionDataSaveLoadManagerInstance == null) return;


        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSize(out Vector2 size))
        {
            _sizeXInputField.SetInputFieldText(size.x);
        }
        else
        {
            _sizeXInputField.SetInputFieldText(_cursorAdjustConfig.DefaultSizeM.x);
        }
    }

    //サイズYのInputFieldへの現在のオプションの値の反映
    public void SetCurrentSizeYToInputField()
    {
        if (_optionDataSaveLoadManagerInstance == null) return;


        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSize(out Vector2 size))
        {
            _sizeYInputField.SetInputFieldText(size.y);
        }
        else
        {
            _sizeYInputField.SetInputFieldText(_cursorAdjustConfig.DefaultSizeM.y);
        }
    }

    //サイズスケールのInputFieldへの現在のオプションの値の反映
    public void SetCurrentSizeScaleToInputField()
    {
        if (_optionDataSaveLoadManagerInstance == null) return;


        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSizeScale(out float sizeScaleRate))
        {
            _sizeScaleInputField.SetInputFieldText(sizeScaleRate);
        }
        else
        {
            _sizeScaleInputField.SetInputFieldText(_cursorAdjustConfig.DefaultSizeScale);
        }
    }



    async void OnEnable()
    {
        //インスタンスが取得できていなければ取得する
        if (_optionDataSaveLoadManagerInstance == null) _optionDataSaveLoadManagerInstance = await OptionDataSaveLoadManager.GetInstanceAsync(this.GetCancellationTokenOnDestroy());

        SetCurrentValueToAllInputField();

        _centerXInputField.OnInputtedValue += OnInputtedCenterX;
        _centerYInputField.OnInputtedValue += OnInputtedCenterY;
        _sizeXInputField.OnInputtedValue += OnInputtedSizeX;
        _sizeYInputField.OnInputtedValue += OnInputtedSizeY;
        _sizeScaleInputField.OnInputtedValue += OnInputtedSizeScale;

        _centerXInputField.OnDeselected += SetCurrentCenterXToInputField;
        _centerYInputField.OnDeselected += SetCurrentCenterYToInputField;
        _sizeXInputField.OnDeselected += SetCurrentSizeXToInputField;
        _sizeYInputField.OnDeselected += SetCurrentSizeYToInputField;
        _sizeScaleInputField.OnDeselected += SetCurrentSizeScaleToInputField;
    }

    void OnDisable()
    {
        _centerXInputField.OnInputtedValue -= OnInputtedCenterX;
        _centerYInputField.OnInputtedValue -= OnInputtedCenterY;
        _sizeXInputField.OnInputtedValue -= OnInputtedSizeX;
        _sizeYInputField.OnInputtedValue -= OnInputtedSizeY;
        _sizeScaleInputField.OnInputtedValue -= OnInputtedSizeScale;

        _centerXInputField.OnDeselected -= SetCurrentCenterXToInputField;
        _centerYInputField.OnDeselected -= SetCurrentCenterYToInputField;
        _sizeXInputField.OnDeselected -= SetCurrentSizeXToInputField;
        _sizeYInputField.OnDeselected -= SetCurrentSizeYToInputField;
        _sizeScaleInputField.OnDeselected -= SetCurrentSizeScaleToInputField;
    }

    //現在の値を各InputFieldに反映する(ロードをしても値が取得できない場合はCursorAdjustConfigに設定されたデフォルトの値を使用する)
    void SetCurrentValueToAllInputField()
    {
        Debug.Log("1");

        if (_optionDataSaveLoadManagerInstance == null) return;

        Debug.Log("2");

        //カーソル補正時の中心位置の設定の値をInputFieldに反映する
        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustCenterPosition(out Vector2 centerPosition))
        {
            _centerXInputField.SetInputFieldText(centerPosition.x);
            _centerYInputField.SetInputFieldText(centerPosition.y);
        }
        else//ロードをしても値が取得できない場合はCursorAdjustConfigに設定されたデフォルトの値を使用する
        {
            _centerXInputField.SetInputFieldText(_cursorAdjustConfig.DefaultCenterM.x);
            _centerYInputField.SetInputFieldText(_cursorAdjustConfig.DefaultCenterM.y);
        }


        //カーソル補正時のサイズの設定の値をInputFieldに反映する
        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSize(out Vector2 size))
        {
            _sizeXInputField.SetInputFieldText(size.x);
            _sizeYInputField.SetInputFieldText(size.y);
        }
        else//ロードをしても値が取得できない場合はCursorAdjustConfigに設定されたデフォルトの値を使用する
        {
            _sizeXInputField.SetInputFieldText(_cursorAdjustConfig.DefaultSizeM.x);
            _sizeYInputField.SetInputFieldText(_cursorAdjustConfig.DefaultSizeM.y);
        }

        //カーソル補正時のサイズスケールの設定の値をInputFieldに反映する
        if (_optionDataSaveLoadManagerInstance.CursorAdjustDataSaveLoadInstance.LoadCursorAdjustSizeScale(out float sizeScaleRate))
        {
            _sizeScaleInputField.SetInputFieldText(sizeScaleRate);
        }
        else
        {
            _sizeScaleInputField.SetInputFieldText(_cursorAdjustConfig.DefaultSizeScale);
        }
    }
}
