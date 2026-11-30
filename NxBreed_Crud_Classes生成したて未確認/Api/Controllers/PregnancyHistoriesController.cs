using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.pregnancy_history;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("PregnancyHistories")]
    public class PregnancyHistoriesController : NxDataController<PregnancyHistory, Guid>
    {
        public PregnancyHistoriesController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<PregnancyHistory, Guid> CreateMgrInstance(Guid userId)
        {
            return new PregnancyHistoryMgr(_db, _tenantCode, userId);
        }
    }
}
