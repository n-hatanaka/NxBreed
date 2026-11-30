using NxBreed.Shared.estrus_schedule;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncEstrusSchedules
{
    public interface ISyncEstrusSchedulesMgr
        : ISyncBaseDataObjMgr<EstrusSchedule, SyncEstrusSchedules, Guid>
    {

    }

    public class SyncEstrusSchedulesMgr
        : SyncBaseDataObjMgr<EstrusSchedule, SyncEstrusSchedules, Guid>,
          ISyncEstrusSchedulesMgr
    {
        public override string ApiRoute => "EstrusSchedules";

        public SyncEstrusSchedulesMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new EstrusScheduleMgr(db, tenantCode, currentUserId);
        }
    }
}
