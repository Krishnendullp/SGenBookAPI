using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGen.DataAccess.Helpers;
using SGen.DataAccess.Interfaces;
using SGen.DomainServices.Common;
using SGen.Models.Common;
using SGen.Models.DTOs;
using SGen.Models.Entities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace SGen.Web.Api.Controllers.InventoryController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class PurchaseController : ControllerBase
    {
        private readonly BaseCrudService<PurchaseOrder> _service;

        public PurchaseController(IGenericRepository<PurchaseOrder> repo, IdentityServices identityService, IPrimaryKeyGenerator key)
        {
            _service = new BaseCrudService<PurchaseOrder>(repo, identityService ,key);
        }

        [HttpGet("whoami")]
        public IActionResult WhoAmI()
        {
            return Ok(new
            {
                TenantId = _service._identity.TenantId,
                CompanyId = _service._identity.CompanyId,
                UserId = _service._identity.UserId
            });
        }

        //[HttpPost("GetAll")]
        //public async Task<ActionResult<SearchResponse<PurchaseOrder>>> GetAll(SearchPayload objModel)
        //{
        //    if (objModel == null || objModel.Page < 0 || objModel.Size <= 0)
        //    {
        //        return BadRequest("Invalid page or size parameters.");
        //    }

        //    // Service থেকে IEnumerable<T> নেবো
        //    var data = await _service.GetAllAsync(x => ((PurchaseOrder)(object)x).IsActive == true);

        //    if (data == null)
        //    {
        //        return NotFound("No data available.");
        //    }

        //    // Store original data to avoid modification issues
        //    var originalData = data.ToList(); // Convert to List to prevent lazy evaluation issues

        //    // Filtering (memory-based with reflection)
        //    var filteredData = originalData; // Work on a copy
        //    if (objModel.Filter?.Any() == true)
        //    {
        //        foreach (var f in objModel.Filter)
        //        {
        //            var property = typeof(PurchaseOrder).GetProperty(f.Field);
        //            if (property != null)
        //            {
        //                filteredData = filteredData.Where(x =>
        //                {
        //                    var value = property.GetValue(x) as string;
        //                    return value?.Contains(f.Value) ?? false;
        //                }).ToList(); // Materialize to List
        //            }
        //        }
        //    }
        //    else
        //    {
        //        filteredData = originalData.ToList(); // If no filter, use original data
        //    }

        //    // Sorting (memory-based with reflection)
        //    var sortedData = filteredData;
        //    if (!string.IsNullOrEmpty(objModel.Sort?.Field))
        //    {
        //        var property = typeof(PurchaseOrder).GetProperty(objModel.Sort.Field);
        //        if (property != null)
        //        {
        //            sortedData = objModel.Sort.Direction?.ToLower() == "desc"
        //                ? sortedData.OrderByDescending(x => property.GetValue(x)).ToList()
        //                : sortedData.OrderBy(x => property.GetValue(x)).ToList();
        //        }
        //    }
        //    else
        //    {
        //        sortedData = filteredData.ToList(); // If no sort, use filtered data
        //    }

        //    // Pagination (memory-based)
        //    var total = sortedData.Count();
        //    var paginatedData = sortedData
        //        .Skip(objModel.Page * objModel.Size)
        //        .Take(objModel.Size)
        //        .ToList();

        //    if (!paginatedData.Any() && total > 0 && objModel.Page * objModel.Size >= total)
        //    {
        //        return BadRequest("Page number exceeds total available records.");
        //    }

        //    return Ok(new SearchResponse<PurchaseOrder>
        //    {
        //        Total = total,
        //        Items = paginatedData
        //    });
        //}

        [HttpPost("GetAll")]
        public async Task<SearchResponse<PurchaseOrder>> GetAll([FromBody] SearchPayload payload)
        {
            return await _service.GetAllAsync(payload);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var entity = await _service.GetByIdAsync(id);
            if (entity == null) return NotFound();
            return Ok(entity);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] PurchaseOrder model)
        {
            var created = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.CreatedBy }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] PurchaseOrder model)
        {
            if (id != model.PoId) return BadRequest();

            var updated = await _service.UpdateAsync(model);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            //await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
