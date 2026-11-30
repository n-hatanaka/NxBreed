using NxBreed.Shared.aiet_history;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncAietHistories
{
    public interface ISyncAietHistoriesMgr
        : ISyncBaseDataObjMgr<AietHistory, SyncAietHistories, Guid>
    {

    }

    public class SyncAietHistoriesMgr
        : SyncBaseDataObjMgr<AietHistory, SyncAietHistories, Guid>,
          ISyncAietHistoriesMgr
    {
        public override string ApiRoute => "AietHistories";

        public SyncAietHistoriesMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new AietHistoryMgr(db, tenantCode, currentUserId);
        }
    }
}
