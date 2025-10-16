using Microsoft.AspNetCore.Mvc;
using ToDoAPI.Interfaces;
using ToDoAPI.Models;
using ToDoAPI.Helper;
using System.Threading.Tasks;
using System;

namespace ToDoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoItemsController : ControllerBase
    {
        private readonly ITodoRepository _todoRepository;

        public TodoItemsController(ITodoRepository todoRepository)
        {
            _todoRepository = todoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            try
            {
                var items = await _todoRepository.GetAllAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = ErrorCode.CouldNotCreateItem, message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { errorCode = ErrorCode.TodoItemNameAndNotesRequired, message = "ID is required." });

            try
            {
                var item = await _todoRepository.GetByIdAsync(id);
                if (item == null)
                    return NotFound(new { errorCode = ErrorCode.RecordNotFound, message = "Item not found." });
                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = ErrorCode.CouldNotCreateItem, message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TodoItem item)
        {
            if (item == null)
                return BadRequest(new { errorCode = ErrorCode.TodoItemNameAndNotesRequired, message = "Item is required." });
            if (!ModelState.IsValid)
                return BadRequest(new { errorCode = ErrorCode.TodoItemNameAndNotesRequired, message = "Validation failed.", details = ModelState });

            try
            {
                await _todoRepository.InsertAsync(item);
                return CreatedAtAction(nameof(Get), new { id = item.ID }, item);    
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = ErrorCode.CouldNotCreateItem, message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] TodoItem item)
        {
            if (item == null)
                return BadRequest(new { errorCode = ErrorCode.TodoItemNameAndNotesRequired, message = "Item is required." });
            if (!ModelState.IsValid)
                return BadRequest(new { errorCode = ErrorCode.TodoItemNameAndNotesRequired, message = "Validation failed.", details = ModelState });
            if (id != item.ID)
                return BadRequest(new { errorCode = ErrorCode.TodoItemIDInUse, message = "ID mismatch." });

            try
            {
                var exists = await _todoRepository.DoesItemExistAsync(id);
                if (!exists)
                    return NotFound(new { errorCode = ErrorCode.RecordNotFound, message = "Item not found." });

                await _todoRepository.UpdateAsync(item);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = ErrorCode.CouldNotUpdateItem, message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest(new { errorCode = ErrorCode.TodoItemNameAndNotesRequired, message = "ID is required." });

            try
            {
                var exists = await _todoRepository.DoesItemExistAsync(id);
                if (!exists)
                    return NotFound(new { errorCode = ErrorCode.RecordNotFound, message = "Item not found." });

                await _todoRepository.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = ErrorCode.CouldNotDeleteItem, message = $"Internal server error: {ex.Message}" });
            }
        }
    }
}
