using NxRebuild.shared;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals;
using NxBreed.Shared.individuals;
using NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoList;
using NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoBuyHistories;

namespace NxBreed.Client.Services
{
    // 簡易グローバルストレージ：NutritionPropertiesMgr を格納するために使います。
    // 起動後に必要なタイミングで GlobalState.NutritionPropertiesMgr = new NutritionPropertiesMgr(...);
    public static class GlobalState
    {
        //このアプリでは基本的に同期前提のためSyncへのアクセスが基本になる
        public static ICatalogIndividualsMgr? CatalogIndividualsMgr { get; set; }
        public static SyncScheduler<Guid>? CatIndividualsScheduler { get; set; }
        public static ISyncIndividualsMgr? IndividualMgr { get; set; }
        public static SyncSemenEmbryoListMgr SemenEmbryoMgr { get; set; }
        public static SyncSemenEmbryoBuyHistoriesMgr SemenEmbryoBuyHistoryMgr { get; set; }
        public static SyncScheduler<Guid>? SemenEmbryoScheduler { get; set; }

        //MainWnd の初期化は、!DbState.IsInitialized のときだけ走ります。
        //ログアウト→再ログインをリロードなしで行うと、初期化が丸ごとスキップされて、
        //前のユーザー・前のテナントのオブジェクトとデータが、そのまま使われます。
        //WASMごと作り直すのが、いちばん確実です。
        public static void Reset() {

        }
    }
}
