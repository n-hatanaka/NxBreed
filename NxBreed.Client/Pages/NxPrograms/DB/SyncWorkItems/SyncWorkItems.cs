using NxBreed.Shared.workitems;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncWorkItems
{
    public class SyncWorkItems : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IWorkItems
    {
        public override string ApiRoute => "WorkItems";
    }
}
