namespace BranchBookingSystem.API.Controllers
{

	[Route("api/v{version:apiVersion}/[controller]")]
	[ApiVersion("1.0")]
	[ApiController]
	[Produces("application/json")]
	public class BranchController : ControllerBase
	{
		private readonly BranchRepository _repo;

		public BranchController(BranchRepository repo)
		{
			_repo = repo;
		}

		[HttpGet]
		[Route("GetBranches")]
		[SwaggerOperation(
		  Summary = "Get list of branches",
		  Description = "Get  list of branches",
		  OperationId = "GetBranches",
		  Tags = new[] { "Branch" })
		]
		public async Task<List<Branch>> GetBranches()
		{
			return await _repo.GetBranches();
		}

		[HttpGet]
		[Route("GetBranchById")]
		[SwaggerOperation(
		  Summary = "Get branch by Id",
		  Description = "Get  branch by Id",
		  OperationId = "GetBranchById",
		  Tags = new[] { "Branch" })
		]
		public async Task<Branch> GetBranchById(int branchId)
		{
			return await _repo.GetBranchById(branchId);
		}

		[HttpPut]
		[Route("UpdateBranch")]
		[SwaggerOperation(
		  Summary = "Get list of branches",
		  Description = "Get  list of branches",
		  OperationId = "GetBranches",
		  Tags = new[] { "Branch" })
		]
		public async Task<UpdateBranchResponse> UpdateBranch([FromBody] UpdateBranchRequest request)
		{
			return await _repo.UpdateBranch(request);
		}		

		[HttpPut]
		[Route("UpdateBranchStatus")]
		[SwaggerOperation(
		  Summary = "Get list of branches",
		  Description = "Get  list of branches",
		  OperationId = "UpdateBranchStatus",
		  Tags = new[] { "Branch" })
		]
		public async Task<UpdateBranchStatusResponse> UpdateBranchStatus([FromBody] UpdateBranchStatusRequest request)
		{
			return await _repo.UpdateBranchStatus(request);
		}

		[HttpPost]
		[Route("AddBranch")]
		[SwaggerOperation(
			  Summary = "Creates a new branch",
			  Description = "Creates a new branch",
			  OperationId = "AddBranch",
			  Tags = new[] { "Branch" })
			]
		public async Task<AddBranchResponse> AddBranch([FromBody] AddBranchRequest request)
		{
			return await _repo.AddBranch(request);
		}


		/*
		 * private readonly DataContext _context;

		public BranchesController(DataContext context)
		{
			_context = context;
		}

		[HttpGet]
		[Route("GetBranches")]
		[SwaggerOperation(
			  Summary = "Get list of branches",
			  Description = "Get  list of branches",
			  OperationId = "GetBranches",
			  Tags = new[] { "Branches" })
			]
		public async Task<IActionResult> GetBranches()
		{
			var branches = await _context.Branches.ToListAsync();
			return Ok(branches);
		}

		[HttpGet]
		[Route("GetBranchById")]
		[SwaggerOperation(
			  Summary = "Get branch by Id",
			  Description = "Get  branch by Id",
			  OperationId = "GetBranchById",
			  Tags = new[] { "Branches" })
			]
		public async Task<IActionResult> GetBranchById(int id)
		{
			var branch = await _context.Branches.FindAsync(id);

			if (branch == null)
				return NotFound();

			return Ok(branch);
		}

		[HttpPost]
		[Route("AddBranch")]
		[SwaggerOperation(
			  Summary = "Creates a new branch",
			  Description = "Creates a new branch",
			  OperationId = "AddBranch",
			  Tags = new[] { "Branches" })
			]
		public async Task<IActionResult> CreateBranch([FromBody] Branch branch)
		{
			//if (branch == null || string.IsNullOrWhiteSpace(branch.Name))
			//	return BadRequest(new { success = false, message = "Branch Name is required" });

			//_context.Branches.Add(branch);
			//await _context.SaveChangesAsync();

			//return Ok(new { success = true, branchId = branch.BranchId });

			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			_context.Branches.Add(branch);
			await _context.SaveChangesAsync();

			return CreatedAtAction(nameof(GetBranchById), new { id = branch.BranchId }, branch);

		}

		[HttpPut]
		[Route("UpdateBranch")]
		[SwaggerOperation(
			  Summary = "Update branch info",
			  Description = "Update branch info",
			  OperationId = "UpdateBranch",
			  Tags = new[] { "Branches" })
			]
		public async Task<IActionResult> UpdateBranch(int id, Branch branch)
		{
			if (id != branch.BranchId)
				return BadRequest();

			_context.Entry(branch).State = EntityState.Modified;

			await _context.SaveChangesAsync();

			return NoContent();
		}

		[HttpDelete]
		[Route("DeleteBranch")]
		[SwaggerOperation(
			  Summary = "Delete branch info",
			  Description = "Delete branch info",
			  OperationId = "DeleteBranch",
			  Tags = new[] { "Branches" })
			]
		public async Task<IActionResult> DeleteBranch(int id)
		{
			var branch = await _context.Branches.FindAsync(id);

			if (branch == null)
				return NotFound();

			_context.Branches.Remove(branch);
			await _context.SaveChangesAsync();

			return NoContent();
		}
		*/
	}
}