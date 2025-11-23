using Microsoft.AspNetCore.Mvc;
using Pawchums.Api.Models;
using Pawchums.Api.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Pawchums.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestRescueController : ControllerBase
    {
        private readonly IRequestRescueRepository _repository;

        public RequestRescueController(IRequestRescueRepository repository)
        {
            _repository = repository;
        }

        // GET: api/RequestRescue
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Requestrescue>>> GetRequestrescues()
        {
            var requestrescues = await _repository.GetAllAsync();
            return Ok(requestrescues);
        }

        // GET: api/RequestRescue/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Requestrescue>> GetRequestrescue(Guid id)
        {
            var requestrescue = await _repository.GetByIdAsync(id);
            if (requestrescue == null)
            {
                return NotFound();
            }
            return Ok(requestrescue);
        }

        // POST: api/RequestRescue
        [HttpPost]
        public async Task<ActionResult<Requestrescue>> PostRequestrescue(Requestrescue requestrescue)
        {
            await _repository.AddAsync(requestrescue);
            return CreatedAtAction(nameof(GetRequestrescue), new { id = requestrescue.Id }, requestrescue);
        }

        // PUT: api/RequestRescue/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRequestrescue(Guid id, Requestrescue requestrescue)
        {
            if (id != requestrescue.Id)
            {
                return BadRequest();
            }

            try
            {
                await _repository.UpdateAsync(requestrescue);
            }
            catch (Exception)
            {
                if (await _repository.GetByIdAsync(id) == null)
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/RequestRescue/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRequestrescue(Guid id)
        {
            var requestrescue = await _repository.GetByIdAsync(id);
            if (requestrescue == null)
            {
                return NotFound();
            }

            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}
