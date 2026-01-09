using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Sellers.Api.Dto;
using Sellers.Api.Messaging;
using Sellers.Application.Contracts;
using Sellers.Application.Dtos.Sellers;
using Sellers.Application.Services.Sellers;

namespace Sellers.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SellersController : ControllerBase
{
    private readonly ISellerService _service;
    private readonly RabbitMqPublisher _publisher;

    public SellersController(
        ISellerService service,
        RabbitMqPublisher publisher)
    {
        _service = service;
        _publisher = publisher;
    }

    // GET /api/sellers
    [HttpGet]
    public async Task<ActionResult<PagedResult<SellerResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _service.GetAllAsync(search, page, pageSize, ct);
        return Ok(result);
    }

    // GET /api/sellers/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SellerResponse>> GetById(
        Guid id,
        CancellationToken ct)
    {
        var seller = await _service.GetByIdAsync(id, ct);

        if (seller is null)
            return NotFound();

        return Ok(seller);
    }

    // POST /api/sellers
    [HttpPost]
    public async Task<ActionResult<SellerResponse>> Create(
        [FromBody] CreateSellerRequest request,
        CancellationToken ct)
    {
        var (ok, error, data) = await _service.CreateAsync(request, ct);

        if (!ok)
        {
            if (error == "Email already exists.")
                return Conflict(new { error });

            return BadRequest(new { error });
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = data!.Id },
            data);
    }

    // PUT /api/sellers/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SellerResponse>> Update(
        Guid id,
        [FromBody] UpdateSellerRequest request,
        CancellationToken ct)
    {
        var (ok, error, data) = await _service.UpdateAsync(id, request, ct);

        if (!ok)
        {
            if (error == "Seller not found.")
                return NotFound(new { error });

            if (error == "Email already exists.")
                return Conflict(new { error });

            return BadRequest(new { error });
        }

        return Ok(data);
    }

    // DELETE /api/sellers/{id} (soft delete)
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken ct)
    {
        var (ok, error) = await _service.DeleteAsync(id, ct);

        if (!ok)
            return NotFound(new { error });

        return NoContent();
    }

    [HttpPost("bulk")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> BulkUpload(
        [FromForm] BulkSellerUploadRequest request,
        CancellationToken ct)
    {
        if (request.File is null || request.File.Length == 0)
            return BadRequest(new { error = "File is required." });

        if (!Path.GetExtension(request.File.FileName)
                .Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "Only .xlsx is supported." });

        var jobId = Guid.NewGuid();
        var published = 0;

        using var ms = new MemoryStream();
        await request.File.CopyToAsync(ms, ct);
        ms.Position = 0;

        using var wb = new XLWorkbook(ms);
        var ws = wb.Worksheets.First();

        // Excel esperado:
        // Row 1: Name | Email
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

        for (int r = 2; r <= lastRow; r++)
        {
            var name = ws.Cell(r, 1).GetString().Trim();
            var email = ws.Cell(r, 2).GetString().Trim();

            _publisher.Publish(new BulkSellerMessage
            {
                JobId = jobId,
                RowNumber = r,
                Name = name,
                Email = email
            });

            published++;
        }

        // 🔁 async real: solo encola, no procesa
        return Accepted(new
        {
            jobId,
            published
        });
    }

}
