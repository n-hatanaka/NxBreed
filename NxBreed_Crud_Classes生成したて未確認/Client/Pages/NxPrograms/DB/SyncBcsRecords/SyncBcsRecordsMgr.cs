using NxBreed.Shared.bcs_records;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncBcsRecords
{
    public interface ISyncBcsRecordsMgr
        : ISyncBaseDataObjMgr<BcsRecord, SyncBcsRecords, Guid>
    {

    }

    public class SyncBcsRecordsMgr
        : SyncBaseDataObjMgr<BcsRecord, SyncBcsRecords, Guid>,
          ISyncBcsRecordsMgr
    {
        public override string ApiRoute => "BcsRecords";

        public SyncBcsRecordsMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new BcsRecordMgr(db, tenantCode, currentUserId);
        }
    }
}
