using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.individuals;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;
namespace NxBreed.Api.Controllers
{

    [ApiController]
    [Route("Individuals")]
    public class IndividualsController : NxDataController<Individuals, Guid>
    {
        public IndividualsController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<Individuals, Guid> CreateMgrInstance(Guid userId)
        {
            return new IndividualMgr(_db, _tenantCode, userId);
        }

    }
}
