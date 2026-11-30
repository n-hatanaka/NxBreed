using NxBreed.Shared.semen_embryo_buy_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncSemenEmbryoBuyHistories
{
    public class SyncSemenEmbryoBuyHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, ISemenEmbryoBuyHistory
    {
        public override string ApiRoute => "SemenEmbryoBuyHistories";
    }
}
