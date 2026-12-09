using System.Collections.Generic;

namespace BakuonOfflinePatch
{
    /// <summary>
    /// 本編に入手経路がないキャラを、他MODが「所持扱い」にするための窓口。
    /// ログイン時 (NCMBManager.GetUserData パッチ) に所持数を1にし、選択キャラの切り替え対象から外す。
    /// 現在の対象はガンナー坂本のみ (Bakuon2Plus が登録)。
    /// 他MODはリフレクションで呼ぶ: Type "BakuonOfflinePatch.ModGrantedUnits" の Grant(int unitID)。
    /// ログインより前 (プラグインの Awake) に呼ぶこと。
    /// </summary>
    public static class ModGrantedUnits
    {
        private static readonly HashSet<int> granted = new HashSet<int>();

        public static void Grant(int unitID)
        {
            if (granted.Add(unitID))
                LogHelper.LogInfo($"[ModGrantedUnits] {(UnitData.enumUnitID)unitID} を所持扱いにします");
        }

        public static bool IsGranted(UnitData.enumUnitID unitID)
        {
            return granted.Contains((int)unitID);
        }
    }
}
