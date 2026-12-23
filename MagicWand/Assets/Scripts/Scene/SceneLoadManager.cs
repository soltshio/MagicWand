using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

//作成者:杉山
//シーンのロードを管理する機能、前のシーンが何であったかも管理する

public static class SceneLoadManager
{
    // 前のシーン
    public static ESceneName? PreviousSceneName { get; private set; }


    public static void LoadScene(ESceneName sceneName,SceneNameList sceneNameList)
    {
        if (!sceneNameList.TryGetSceneIndex(sceneName, out int sceneIndex))
        {
            Debug.LogError($"{sceneName}のインデックスが取得できませんでした。");
            return;
        }

        PreviousSceneName = sceneName;
        SceneManager.LoadScene(sceneIndex);
    }

    public static async UniTask LoadSceneAsync(ESceneName sceneName, SceneNameList sceneNameList, CancellationToken ct)
    {
        if (!sceneNameList.TryGetSceneIndex(sceneName, out int sceneIndex))
        {
            Debug.LogError($"{sceneName}のインデックスが取得できませんでした。");
            return;
        }

        PreviousSceneName = sceneName;
        await SceneManager.LoadSceneAsync(sceneIndex).ToUniTask(cancellationToken: ct);
    }
}
