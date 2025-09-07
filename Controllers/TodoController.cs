using Microsoft.AspNetCore.Mvc;

namespace MyBlazorApp.Controllers;

// This attribute identifies the class as a Web API controller.
[ApiController]
// This sets the route template for the controller. It will be accessible at "/api/todo".
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    // A static list to act as our in-memory "database".
    private static readonly List<TodoItem> TodoItems = new()
    {
        new TodoItem { Id = 1, Title = "Learn Blazor", IsCompleted = false },
        new TodoItem { Id = 2, Title = "Build a backend API", IsCompleted = false }
    };
    private static long _nextId = 3;

    // HTTP GET: /api/todo
    // This endpoint retrieves all the to-do items.
    [HttpGet]
    public ActionResult<List<TodoItem>> GetTodoItems()
    {
        return Ok(TodoItems);
    }

    // HTTP POST: /api/todo
    // This endpoint creates a new to-do item.
    [HttpPost]
    public ActionResult<TodoItem> PostTodoItem(TodoItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
        {
            return BadRequest("Task title cannot be empty.");
        }

        item.Id = _nextId++;
        item.IsCompleted = false;
        TodoItems.Add(item);
        
        // Returns a 201 Created status with the new item.
        return CreatedAtAction(nameof(GetTodoItems), new { id = item.Id }, item);
    }

    // HTTP DELETE: /api/todo/{id}
    // This endpoint deletes a to-do item by its ID.
    [HttpDelete("{id}")]
    public IActionResult DeleteTodoItem(long id)
    {
        var todoItem = TodoItems.FirstOrDefault(i => i.Id == id);
        if (todoItem == null)
        {
            return NotFound();
        }
        TodoItems.Remove(todoItem);
        
        // Returns a 204 No Content status indicating success.
        return NoContent();
    }
}

// In a larger app, this class would be in its own file in a Shared project.
public class TodoItem
{
    public long Id { get; set; }
    public string? Title { get; set; }
    public bool IsCompleted { get; set; }
}