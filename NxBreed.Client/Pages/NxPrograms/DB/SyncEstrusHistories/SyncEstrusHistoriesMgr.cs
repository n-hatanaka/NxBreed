using NxBreed.Shared.estrus_history;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncEstrusHistories
{
    public interface ISyncEstrusHistoriesMgr
        : ISyncBaseDataObjMgr<EstrusHistory, SyncEstrusHistories, Guid>
    {

    }

    public class SyncEstrusHistoriesMgr
        : SyncBaseDataObjMgr<EstrusHistory, SyncEstrusHistories, Guid>,
          ISyncEstrusHistoriesMgr
    {
        public override string ApiRoute => "EstrusHistories";

        public SyncEstrusHistoriesMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new EstrusHistoryMgr(db, tenantCode, currentUserId);
        }
    }
}
