using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

//作成者:杉山
//魔法の選択

public class MagicCircleSelectManager : MonoBehaviour
{
    [SerializeField]
    MagicSpheresList _magicSpheresList;

    [SerializeField]
    CastHistory _castHistory;

    [SerializeField]
    MagicSphereLeadEffectController _magicSphereLeadEffectController;

    [Tooltip("魔法陣のなぞった線を描画する機能")] [SerializeField]
    MagicSphereTrail _magicSphereTrail;

    EMagic[] _dummyPreTraceSelectableMagics;

    public event Action<EMagic,int> OnSelectMagic;//魔法を選択したことを通知する(第一引数に選んだ魔法、第二引数に選んだ球の番号を入れる)


    //魔法選択処理(選択した魔法の種類を返す)
    //magicFirstTraceIndexArrayはそれぞれの魔法の最初になぞる魔法球の番号配列(要素番号がそのまま最初になぞる魔法球の番号となっている)
    public async UniTask<EMagic> SelectAsync(EMagic[] firstTraceMagicBySphereIndex, CancellationToken ct)
    {
        //なぞれるものだけ杖で差した時に反応があるようにする
        SwitchEnableSelectableMagicSphereComponent(firstTraceMagicBySphereIndex,true);

        //誘導演出
        _magicSphereLeadEffectController.ActiveLeadEffect(null, _dummyPreTraceSelectableMagics, firstTraceMagicBySphereIndex);

        //いずれかが決定されるまで待つ
        MagicSphereHoverTouchChecker magicSphereHoverTouchChecker = new(_magicSpheresList);
        int selectedMagicSphereindex = await magicSphereHoverTouchChecker.WaitUntilSubmitAnyMagicSphere(ct);//決定された球番号

        EMagic selectedMagic = firstTraceMagicBySphereIndex[selectedMagicSphereindex];//決定された魔法の種類

        //杖で指しても反応がないようにする
        SwitchEnableSelectableMagicSphereComponent(firstTraceMagicBySphereIndex, false);

        //選択した魔法を通知
        OnSelectMagic?.Invoke(selectedMagic,selectedMagicSphereindex);

        //詠唱の履歴に追加
        _castHistory.CreateNewCastInfo();
        _castHistory.AddNewTraceInfo(firstTraceMagicBySphereIndex, selectedMagicSphereindex);

        //なぞった球の位置を魔法陣の線の描画機能に伝える
        _magicSphereTrail.Add(_magicSpheresList.MagicSphereObjects[selectedMagicSphereindex].transform.localPosition);
        //魔法陣の線を詠唱状態の色にする
        _magicSphereTrail.StartCast(selectedMagic);

        //決定された球番号と魔法の種類を返す
        return selectedMagic;
    }

    //選択可能な魔法球の選択時に必要な機能のオンオフを切り替える
    void SwitchEnableSelectableMagicSphereComponent(EMagic[] firstTraceMagicBySphereIndex,bool isEnabled)
    {
        for(int i=0; i<firstTraceMagicBySphereIndex.Length ;i++)
        {
            if (firstTraceMagicBySphereIndex[i] == EMagic.None) continue;

            var hoverTouchReceiver = _magicSpheresList.GetComponentFromMagicSphere<HoverTouchedReceiver>(i);
            hoverTouchReceiver.enabled = isEnabled;

            var selectMagicSphereEffect = _magicSpheresList.GetComponentFromMagicSphere<SelectMagicSphereEffect>(i);
            selectMagicSphereEffect.enabled = isEnabled;
            selectMagicSphereEffect.SetMagic(firstTraceMagicBySphereIndex[i]);
        }
    }

    void Awake()
    {
        InitializePreTraceSelectableMagics();
    }

    //誘導演出の前回のなぞりで選択可能な魔法の種類の引数に入れる用のダミーデータの初期化を行う(1詠唱の一番最初のなぞりなので当然、全てNoneに設定しておく)
    void InitializePreTraceSelectableMagics()
    {
        
        _dummyPreTraceSelectableMagics = new EMagic[_magicSpheresList.MagicSphereObjects.Length];

        for(int sphereIndex =0;sphereIndex<_dummyPreTraceSelectableMagics.Length ;sphereIndex++)
        {
            _dummyPreTraceSelectableMagics[sphereIndex] = EMagic.None;
        }
    }
}
