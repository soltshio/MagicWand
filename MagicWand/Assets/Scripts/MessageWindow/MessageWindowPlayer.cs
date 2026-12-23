using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

//作成者:杉山
//メッセージウィンドウの表示を行う機能

public class MessageWindowPlayer : MonoBehaviour
{
    [SerializeField]
    Canvas _messageWindowCanvas;

    [SerializeField]
    TextMeshProUGUI _messageText;

    [Tooltip("セリフを話す時に流すAudioSource")] [SerializeField]
    AudioSource _dialogueAudioSource;

    [Tooltip("セリフを話す時に流す効果音(複数の中からランダムで選択)")] [SerializeField]
    AudioClip[] _dialogueAudioClips;

    [SerializeField]
    float _intervalPerCharacter = 0.1f;

    [SerializeField]
    float _intervalPerString = 2f;

    bool _isRunning = false;

    void Start()
    {
        _messageWindowCanvas.enabled = false;//メッセージウィンドウ関係のUIを非表示
    }

    //セリフを１文字ずつ表示しながら見せていく
    public async UniTask PlayTextAsync(CancellationToken ct, string[] textContents)
    {
        if(_isRunning) return;

        try
        {
            _isRunning = true;

            _messageWindowCanvas.enabled = true;//メッセージウィンドウ関係のUIを表示

            for (int i = 0; i < textContents.Length; i++)
            {
                //テキストの文字を一旦全部消す
                _messageText.text = string.Empty;

                //効果音を決めてから流し始める
                _dialogueAudioSource.clip = DecideRandomDialogueSE();
                _dialogueAudioSource.Play();

                //1文字ずつ表示していく
                await DisplayTextLetterByLetter(ct, textContents[i]);

                //効果音を止める
                _dialogueAudioSource.Stop();

                //少し待ってから次の文の表示へ
                await UniTask.Delay(TimeSpan.FromSeconds(_intervalPerString), cancellationToken: ct);
            }
        }
        catch (System.OperationCanceledException)
        {
            if (_dialogueAudioSource != null) _dialogueAudioSource.Stop();//効果音を止める
        }
        finally
        {
            if (_messageWindowCanvas != null) _messageWindowCanvas.enabled = false;//メッセージウィンドウ関係のUIを非表示
            _isRunning = false;
        }
    }

    AudioClip DecideRandomDialogueSE()
    {
        int randomNum = UnityEngine.Random.Range(0, _dialogueAudioClips.Length);

        return _dialogueAudioClips[randomNum];
    }

    async UniTask DisplayTextLetterByLetter(CancellationToken ct, string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_intervalPerCharacter), cancellationToken: ct);

            _messageText.text += text[i];
        }
    }
}
