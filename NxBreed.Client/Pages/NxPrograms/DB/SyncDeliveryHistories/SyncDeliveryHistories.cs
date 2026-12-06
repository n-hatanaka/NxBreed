using NxBreed.Shared.delivery_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncDeliveryHistories
{
    public class SyncDeliveryHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IDeliveryHistory
    {
        public override string ApiRoute => "DeliveryHistories";
    }
}
