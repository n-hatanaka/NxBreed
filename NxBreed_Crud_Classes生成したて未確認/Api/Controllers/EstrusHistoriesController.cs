using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.estrus_history;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("EstrusHistories")]
    public class EstrusHistoriesController : NxDataController<EstrusHistory, Guid>
    {
        public EstrusHistoriesController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<EstrusHistory, Guid> CreateMgrInstance(Guid userId)
        {
            return new EstrusHistoryMgr(_db, _tenantCode, userId);
        }
    }
}
