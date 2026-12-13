using NxBreed.Shared.individuals;

using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals
{
    public interface ICatalogIndividualsMgr
        : ISyncBaseDataObjMgr<Individuals, CatalogIndividuals, Guid>
    {
        IReadOnlyList<CatalogIndividuals> CatalogList { get; }
    }

    public class CatalogIndividualsMgr
        : SyncBaseDataObjMgr<Individuals, CatalogIndividuals, Guid>,
          ICatalogIndividualsMgr
    {
        private readonly List<CatalogIndividuals> _catalogList = new();

        public IReadOnlyList<CatalogIndividuals> CatalogList => _catalogList;

        public override string ApiRoute => "Individuals";

        public CatalogIndividualsMgr(
            IDbConnection db,
            HttpClient http,
            CustomAuthStateProvider auth,
            Guid tenantCode,
            Guid currentUserId)
            : base(db, http, auth, tenantCode, currentUserId)
        {
            _baseDataObjMgr = new IndividualMgr(db, tenantCode, currentUserId);
        }

        public override async Task<NxOperationResult<Guid>> SyncData()
        {
            return await LoadCatalog(null);
        }
    }
}