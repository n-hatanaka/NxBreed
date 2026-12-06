using NxBreed.Shared.estrus_history;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncEstrusHistories
{
    public class SyncEstrusHistories : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IEstrusHistory
    {
        public override string ApiRoute => "EstrusHistories";
    }
}
