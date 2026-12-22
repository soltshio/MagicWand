using System.Diagnostics.Eventing.Reader;
using Unity.Cinemachine;
using UnityEngine;

//作成者:杉山
//Cinemachineのカメラ切り替えを行うスクリプト

public class CinemachineCameraSwitcher : MonoBehaviour
{
    [SerializeField]
    SerializableDictionary<ECinemachineCameraType, CinemachineCamera> _chinemachineCamerasDictionary;

    [SerializeField]
    ECinemachineCameraType _defaultCinemachineCamera;

    ECinemachineCameraType _currentEnableCinemachineCameraType;

    void Start()
    {
        //デフォルトで指定されたカメラのみを有効化し、それ以外を無効化する
        foreach (var camera in _chinemachineCamerasDictionary)
        {
            camera.Value.enabled = (camera.Key == _defaultCinemachineCamera);
        }

        _currentEnableCinemachineCameraType = _defaultCinemachineCamera;
    }

    //指定されたシネマシンカメラに切り替える
    public void SwitchCamera(ECinemachineCameraType cameraType)
    {
        if (!_chinemachineCamerasDictionary.TryGetValue(cameraType, out CinemachineCamera targetCamera))
        {
            Debug.LogWarning($"指定されたカメラタイプ({cameraType})が設定されていません。");
            return;
        }
        if (!_chinemachineCamerasDictionary.TryGetValue(_currentEnableCinemachineCameraType, out CinemachineCamera preTargetCamera))
        {
            Debug.LogWarning($"指定されたカメラタイプ({cameraType})が設定されていません。");
            return;
        }

        preTargetCamera.enabled = false;
        targetCamera.enabled = true;

        _currentEnableCinemachineCameraType = cameraType;
    }
}
