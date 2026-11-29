using NxBreed.Shared.individuals;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using NxBreed.Shared.individuals;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals
{
    public class SyncIndividuals : SyncBaseDataObj<Guid>, IBaseDataObj<Guid>, IIndividuals
    {
        public override string ApiRoute => "Individuals";

    }
}
