using Cysharp.Threading.Tasks;
using UnityEngine;

//作成者:杉山
//受け取った値からカーソルの補正処理を行う機能

public class CursorAdjustManager : MonoBehaviour
{
    HokuyoDataTransmitter _hokuyoDataTransmitterInstance;
    HokuyoDataReceiver _hokuyoDataReceiverInstance;

    readonly Vector2 _center = new(0.5f, 0.5f);

    //中心位置を補正
    public void AdjustHokuyoCenter(Vector2 currentDetectionPortCenterPos)
    {
        Vector2 deltaCenter = currentDetectionPortCenterPos - _center;
        Vector2 deltaCenterM = CursorPosWithHokuyoPosTransformHandler.FromDetectionPortPosToDetectionMeterPos(deltaCenter, _hokuyoDataReceiverInstance.SizeScale, _hokuyoDataReceiverInstance.SizeM);

        Vector2 trueCenterM = _hokuyoDataReceiverInstance.CenterM + deltaCenterM;

        _hokuyoDataTransmitterInstance.SendCenterM(trueCenterM);
    }

    //サイズを補正
    public void AdjustHokuyoSize(Vector2 currentRightUp, Vector2 currentRightDown, Vector2 currentLeftDown)
    {
        Vector2 currentScaledSize = _hokuyoDataReceiverInstance.SizeM * _hokuyoDataReceiverInstance.SizeScale;

        float trueScaledSizeY = Mathf.Abs(currentRightUp.y - currentRightDown.y) * currentScaledSize.y;
        float trueScaledSizeX = Mathf.Abs(currentRightDown.x - currentLeftDown.x) * currentScaledSize.x;

        Vector2 trueScaledSize = new Vector2(trueScaledSizeX, trueScaledSizeY);

        Vector2 trueSize = trueScaledSize / _hokuyoDataReceiverInstance.SizeScale;

        _hokuyoDataTransmitterInstance.SendSizeM(trueSize);
    }



    async void OnEnable()
    {
        await GetInstanceAsync();
    }

    async UniTask GetInstanceAsync()
    {
        var ct = this.GetCancellationTokenOnDestroy();

        if (_hokuyoDataReceiverInstance==null) _hokuyoDataReceiverInstance = await HokuyoDataReceiver.GetInstanceAsync(ct);
        if (_hokuyoDataTransmitterInstance==null) _hokuyoDataTransmitterInstance = await HokuyoDataTransmitter.GetInstanceAsync(ct);
    }


    
}
