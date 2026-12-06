using NxBreed.Shared.workitems;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncWorkItems
{
    public interface ISyncWorkItemsMgr
        : ISyncBaseDataObjMgr<WorkItems, SyncWorkItems, Guid>
    {

    }

    public class SyncWorkItemsMgr
        : SyncBaseDataObjMgr<WorkItems, SyncWorkItems, Guid>,
          ISyncWorkItemsMgr
    {
        public override string ApiRoute => "WorkItems";

        public SyncWorkItemsMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new WorkItemMgr(db, tenantCode, currentUserId);
        }
    }
}
