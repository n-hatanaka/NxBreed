using NxBreed.Shared.pregnancy_history;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncPregnancyHistories
{
    public interface ISyncPregnancyHistoriesMgr
        : ISyncBaseDataObjMgr<PregnancyHistory, SyncPregnancyHistories, Guid>
    {

    }

    public class SyncPregnancyHistoriesMgr
        : SyncBaseDataObjMgr<PregnancyHistory, SyncPregnancyHistories, Guid>,
          ISyncPregnancyHistoriesMgr
    {
        public override string ApiRoute => "PregnancyHistories";

        public SyncPregnancyHistoriesMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new PregnancyHistoryMgr(db, tenantCode, currentUserId);
        }
    }
}
