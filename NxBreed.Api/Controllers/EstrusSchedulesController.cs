using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.estrus_schedule;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("EstrusSchedules")]
    public class EstrusSchedulesController : NxDataController<EstrusSchedule, Guid>
    {
        public EstrusSchedulesController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<EstrusSchedule, Guid> CreateMgrInstance(Guid userId)
        {
            return new EstrusScheduleMgr(_db, _tenantCode, userId);
        }
    }
}
