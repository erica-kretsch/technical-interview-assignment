using System.Reflection;

using Microsoft.AspNetCore.Mvc;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TasksController(ITaskRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<UserTask>> Get(
        [FromQuery] bool? done,
        [FromQuery] UserTaskPriority? priority)
        => await ((done, priority) switch
            {
                (null, null) => repository.GetAllAsync(),
                _ => repository.GetFilteredAsync(done, priority)
            })
            .OrderBy(t => t.IsDone ? 1 : 0)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Post(
        [FromBody]
        [Bind(nameof(UserTask.Title), nameof(UserTask.Priority), nameof(UserTask.DueDate))]
        UserTask task)
    {
        task = task with
        {
            IsDone = false
        };
        task = await repository.CreateAsync(task);
        return CreatedAtRoute("GetTask", new { id = task.Id }, task);
    }

    [HttpGet("{id}", Name = "GetTask")]
    public async Task<IActionResult> Get(Guid id)
    {
        var task = await repository.GetByIdAsync(id);
        return task is null
            ? NotFound()
            : Ok(task);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(Guid id,
        [Bind(nameof(UserTask.Title), nameof(UserTask.Priority), nameof(UserTask.DueDate), nameof(UserTask.IsDone))]
        [FromBody]
        UserTaskPatch task)
    {
        if (task.Title is not null || task.Priority is not null || task.DueDate.IsSet)
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing is null)
                return NotFound();
            var updated = existing with
            {
                Title = task.Title ?? existing.Title,
                Priority = task.Priority ?? existing.Priority,
                DueDate = task.DueDate.IsSet ? task.DueDate.Value : existing.DueDate,
                IsDone = task.IsDone ?? existing.IsDone
            };
            if (!await repository.UpdateAsync(updated))
                return NotFound();
        }
        else if (task.IsDone is not null)
        {
            if (!await repository.SetDoneAsync(id, task.IsDone.Value))
                return NotFound();
            return NoContent();
        }
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
        Guid id,
        [Bind(nameof(UserTask.Title), nameof(UserTask.Priority), nameof(UserTask.DueDate), nameof(UserTask.IsDone))]
        [FromBody]
        UserTask task)
    {
        if (await repository.UpdateAsync(task with { Id = id }))
           return NoContent();
        return NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (await repository.DeleteAsync(id))
           return NoContent();
        return NotFound();
    }
}
