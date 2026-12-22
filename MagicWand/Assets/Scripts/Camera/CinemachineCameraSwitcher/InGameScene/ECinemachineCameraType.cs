//作成者:杉山
//CinemachineCameraの種類を定義するenum

public enum ECinemachineCameraType
{
    None = -1,//エラー

    //☆インゲームシーン限定
    StartDefaultCamera,//スタート時に最初に設定されるデフォルトカメラ
    WalkCamera,//歩く時のカメラ
    InGameDefaultCamera,//ゲーム時のデフォルトのカメラ
    InGameLookUpCamera,//ゲーム時の見上げるカメラ
}
