using NxBreed.Shared.individuals;
using NxRebuild.Client.Pages.Auth;
using NxRebuild.Client.Pages.NxPrograms.DB;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Client.Pages.NxPrograms.DB.SyncIndividuals
{
    public interface ISyncIndividualsMgr 
        : ISyncBaseDataObjMgr<Individuals, SyncIndividuals, Guid>, IindividualMgr       
    {

    }
    public class SyncIndividualsMgr
        : SyncBaseDataObjMgr<Individuals, SyncIndividuals, Guid>,         
         ISyncIndividualsMgr
    {
        public override string ApiRoute => "Individuals";
        public SyncIndividualsMgr(
                IDbConnection db,
                HttpClient http,
                CustomAuthStateProvider auth,
                Guid tenantCode,
                Guid currentUserId)
                : base(db, http, auth, tenantCode, currentUserId)
        {

            Console.WriteLine($"HTTP={_http}");
            Console.WriteLine($"BASE={_http.BaseAddress}");

            _baseDataObjMgr = new IndividualMgr(db, tenantCode, currentUserId);
        }
    }
}
