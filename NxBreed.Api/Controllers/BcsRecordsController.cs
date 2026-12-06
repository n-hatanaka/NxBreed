using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NxBreed.Shared.bcs_records;
using NxRebuild.Api.Controllers;
using NxRebuild.Api.Models;
using NxRebuild.Api.Schema;
using NxRebuild.shared;
using System.Data;

namespace NxBreed.Api.Controllers
{
    [ApiController]
    [Route("BcsRecords")]
    public class BcsRecordsController : NxDataController<BcsRecord, Guid>
    {
        public BcsRecordsController(
            IConfiguration config,
            UserManager<ApplicationUser> userManager,
            IDatabaseSchemaProvider schemaProvider)
            : base(config, userManager, schemaProvider)
        {

        }

        protected override IsrvBaseDataObjMgr<BcsRecord, Guid> CreateMgrInstance(Guid userId)
        {
            return new BcsRecordMgr(_db, _tenantCode, userId);
        }
    }
}
