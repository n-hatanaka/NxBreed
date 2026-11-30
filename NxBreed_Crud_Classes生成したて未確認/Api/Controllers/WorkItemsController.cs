using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.workitems;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("WorkItems")]
    public class WorkItemsController : NxDataController<WorkItems, Guid>
    {
        public WorkItemsController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<WorkItems, Guid> CreateMgrInstance(Guid userId)
        {
            return new WorkItemMgr(_db, _tenantCode, userId);
        }
    }
}
