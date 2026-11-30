using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.workerlist;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("WorkerList")]
    public class WorkerListController : NxDataController<WorkerList, Guid>
    {
        public WorkerListController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<WorkerList, Guid> CreateMgrInstance(Guid userId)
        {
            return new WorkerMgr(_db, _tenantCode, userId);
        }
    }
}
