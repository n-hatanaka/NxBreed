using NxBreed.Shared.workerlist;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncWorkerList
{
    public interface ISyncWorkerListMgr
        : ISyncBaseDataObjMgr<WorkerList, SyncWorkerList, Guid>
    {

    }

    public class SyncWorkerListMgr
        : SyncBaseDataObjMgr<WorkerList, SyncWorkerList, Guid>,
          ISyncWorkerListMgr
    {
        public override string ApiRoute => "WorkerList";

        public SyncWorkerListMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new WorkerMgr(db, tenantCode, currentUserId);
        }
    }
}
