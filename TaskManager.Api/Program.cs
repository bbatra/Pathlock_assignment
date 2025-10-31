using TaskManager.Api.DTOs;
using TaskManager.Api.Models;
using TaskManager.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add in-memory service
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowReactApp");
app.UseAuthorization();
app.MapControllers();

// Minimal API endpoints for tasks
var taskService = app.Services.GetRequiredService<TaskService>();

app.MapGet("/api/tasks", () =>
{
    var tasks = taskService.GetAllTasks();
    return Results.Ok(tasks);
})
.WithName("GetAllTasks")
.WithOpenApi();

app.MapPost("/api/tasks", (CreateTaskDto dto, TaskService service) =>
{
    if (string.IsNullOrWhiteSpace(dto.Description))
        return Results.BadRequest(new { error = "Description is required" });

    var task = new TaskItem
    {
        Description = dto.Description,
        IsCompleted = false
    };

    var createdTask = service.AddTask(task);
    return Results.Created($"/api/tasks/{createdTask.Id}", createdTask);
})
.WithName("CreateTask")
.WithOpenApi();

app.MapPut("/api/tasks/{id}", (int id, UpdateTaskDto dto, TaskService service) =>
{
    var existingTask = service.GetTaskById(id);
    if (existingTask == null)
        return Results.NotFound(new { error = "Task not found" });

    var updatedTask = new TaskItem
    {
        Id = id,
        Description = dto.Description,
        IsCompleted = existingTask.IsCompleted
    };

    var result = service.UpdateTask(id, updatedTask);
    return Results.Ok(result);
})
.WithName("UpdateTask")
.WithOpenApi();

app.MapPut("/api/tasks/{id}/toggle", (int id, TaskService service) =>
{
    var success = service.ToggleTask(id);
    if (!success)
        return Results.NotFound(new { error = "Task not found" });

    var updatedTask = service.GetTaskById(id);
    return Results.Ok(updatedTask);
})
.WithName("ToggleTask")
.WithOpenApi();

app.MapDelete("/api/tasks/{id}", (int id, TaskService service) =>
{
    var success = service.DeleteTask(id);
    if (!success)
        return Results.NotFound(new { error = "Task not found" });

    return Results.NoContent();
})
.WithName("DeleteTask")
.WithOpenApi();

app.Run();
