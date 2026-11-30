using NxBreed.Shared.workerlist;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncWorkerList
{
    public class SyncWorkerList : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IWorkerList
    {
        public override string ApiRoute => "WorkerList";
    }
}
