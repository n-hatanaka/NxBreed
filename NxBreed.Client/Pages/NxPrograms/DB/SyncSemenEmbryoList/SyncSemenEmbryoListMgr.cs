using NxBreed.Shared.semen_embryo_list;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;
using NxBreed.Shared.semen_embryo_list;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoList
{
    public interface ISyncSemenEmbryoListMgr
        : ISyncBaseDataObjMgr<SemenEmbryoList, SyncSemenEmbryoList, Guid>
    {

    }

    public class SyncSemenEmbryoListMgr
        : SyncBaseDataObjMgr<SemenEmbryoList, SyncSemenEmbryoList, Guid>,
          ISyncSemenEmbryoListMgr
    {
        public override string ApiRoute => "SemenEmbryoList";

        public SyncSemenEmbryoListMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new SemenEmbryoMgr(db, tenantCode, currentUserId);
        }
    }
}
