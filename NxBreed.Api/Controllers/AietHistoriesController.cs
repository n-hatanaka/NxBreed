using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.aiet_history;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("AietHistories")]
    public class AietHistoriesController : NxDataController<AietHistory, Guid>
    {
        public AietHistoriesController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<AietHistory, Guid> CreateMgrInstance(Guid userId)
        {
            return new AietHistoryMgr(_db, _tenantCode, userId);
        }
    }
}
