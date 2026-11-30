using NxBreed.Shared.aiet_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncAietHistories
{
    public class SyncAietHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IAietHistory
    {
        public override string ApiRoute => "AietHistories";
    }
}
