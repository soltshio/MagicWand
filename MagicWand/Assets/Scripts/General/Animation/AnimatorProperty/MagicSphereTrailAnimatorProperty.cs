//作成者:杉山
//魔法陣の線のアニメーションのプロパティ

using System.Collections.Generic;

public class MagicSphereTrailAnimatorProperty
{
    //魔法ごとの詠唱のトリガー
    static readonly Dictionary<EMagic, string> _magicCastTriggerNameDic = new Dictionary<EMagic, string>
    {
        { EMagic.Sun,       "SunCast"    },//太陽
        { EMagic.Star,      "StarCast"   },//星
        { EMagic.Thunder,   "ThunderCast"},//雷
        { EMagic.Rain,      "WaterCast"  },//水
        { EMagic.Time,      "TimeCast"   },//時間
    };

    //魔法ごとの発動のトリガー
    static readonly Dictionary<EMagic, string> _magicInvokeTriggerNameDic = new Dictionary<EMagic, string>
    {
        { EMagic.Sun,       "SunInvoke"    },//太陽
        { EMagic.Star,      "StarInvoke"   },//星
        { EMagic.Thunder,   "ThunderInvoke"},//雷
        { EMagic.Rain,      "WaterInvoke"  },//水
        { EMagic.Time,      "TimeInvoke"   },//時間
    };

    public static bool TryGetMagicCastTriggerName(EMagic magic, out string triggerName)
    {
        if (!_magicCastTriggerNameDic.TryGetValue(magic, out triggerName)) return false;
        return true;
    }

    public static bool TryGetMagicInvokeTriggerName(EMagic magic, out string triggerName)
    {
        if (!_magicInvokeTriggerNameDic.TryGetValue(magic, out triggerName)) return false;

        return true;
    }

    //隠すトリガー
    public static string HideTriggerName = "Hide";
}
