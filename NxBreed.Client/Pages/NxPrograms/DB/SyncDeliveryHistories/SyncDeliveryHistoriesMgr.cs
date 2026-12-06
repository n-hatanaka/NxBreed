using NxBreed.Shared.delivery_history;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncDeliveryHistories
{
    public interface ISyncDeliveryHistoriesMgr
        : ISyncBaseDataObjMgr<DeliveryHistory, SyncDeliveryHistories, Guid>
    {

    }

    public class SyncDeliveryHistoriesMgr
        : SyncBaseDataObjMgr<DeliveryHistory, SyncDeliveryHistories, Guid>,
          ISyncDeliveryHistoriesMgr
    {
        public override string ApiRoute => "DeliveryHistories";

        public SyncDeliveryHistoriesMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new DeliveryHistoryMgr(db, tenantCode, currentUserId);
        }
    }
}
