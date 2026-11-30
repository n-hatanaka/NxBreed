using NxBreed.Shared.semen_embryo_buy_history;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoBuyHistories
{
    public interface ISyncSemenEmbryoBuyHistoriesMgr
        : ISyncBaseDataObjMgr<SemenEmbryoBuyHistory, SyncSemenEmbryoBuyHistories, Guid>
    {

    }

    public class SyncSemenEmbryoBuyHistoriesMgr
        : SyncBaseDataObjMgr<SemenEmbryoBuyHistory, SyncSemenEmbryoBuyHistories, Guid>,
          ISyncSemenEmbryoBuyHistoriesMgr
    {
        public override string ApiRoute => "SemenEmbryoBuyHistories";

        public SyncSemenEmbryoBuyHistoriesMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new SemenEmbryoBuyHistoryMgr(db, tenantCode, currentUserId);
        }
    }
}
