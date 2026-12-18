using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
[DisallowMultipleComponent]
public class BillboardController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Camera _targetCamera;
    [SerializeField] private Renderer _targetRenderer;

    private void OnEnable()
    {
        Initialize();

#if UNITY_EDITOR
        EditorApplication.update += EditorUpdate;
#endif
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        EditorApplication.update -= EditorUpdate;
#endif
    }

    private void Initialize()
    {
        if (_targetRenderer == null) _targetRenderer = GetComponent<Renderer>();
        if (_targetCamera == null) _targetCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (Application.isPlaying) UpdateBillboard(_targetCamera);
    }

#if UNITY_EDITOR
    private void EditorUpdate()
    {
        if (Application.isPlaying) return;
        if (_targetRenderer == null || !_targetRenderer.enabled) return;

        SceneView sceneView = SceneView.lastActiveSceneView;
        if (sceneView == null || sceneView.camera == null) return;

        UpdateBillboard(sceneView.camera);
    }
#endif

    private void UpdateBillboard(Camera camera)
    {
        if (_targetRenderer == null || !_targetRenderer.enabled) return;
        if (camera == null) return;

        Vector3 direction = camera.transform.forward;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f) return;

        direction.Normalize();
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }
}