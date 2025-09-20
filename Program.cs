using MinimalAPI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
List<Tarefas> tarefas = new List<Tarefas>();
int proximoId = 0;

app.MapGet("/tarefas", () =>
{
    return Results.Ok(tarefas);
});

app.MapGet("/tarefas/{id:int}", (int id) =>
{
    Tarefas tarefaEncontrada = null;
    
    for (int i = 0; i < tarefas.Count; i++)
    {
        
        if (tarefas[i].Id == id)
        {
            tarefaEncontrada = tarefas[i];
        }
    }

    if (tarefaEncontrada != null)
    {
        return Results.Ok(tarefaEncontrada);
    }
    else
    {
        return Results.NotFound($"Tarefa com {id},não encontrada");
    }
});

app.MapPut("/tarefas/${id:int}", (int id, Tarefas tarefasAtualizada) =>
{
    var tarefaFoiEncontrada = tarefas.FirstOrDefault(t => t.Id == tarefasAtualizada.Id);

    if (tarefaFoiEncontrada != null) return Results.Ok();

    if (string.IsNullOrWhiteSpace(tarefasAtualizada.Titulo)) return Results.BadRequest("Titulo é obrigatório");
    
    tarefaFoiEncontrada.Titulo = tarefasAtualizada.Titulo;
    tarefaFoiEncontrada.Descricao = tarefasAtualizada.Descricao;
    tarefaFoiEncontrada.Concluido = tarefasAtualizada.Concluido;
    
    return Results.Ok(tarefaFoiEncontrada);

});

app.MapPost("/tarefas", (Tarefas novaTarefa) =>
{
    if (string.IsNullOrWhiteSpace(novaTarefa.Titulo))
    {
        return Results.BadRequest("O Titulo é obrigatório");
    }

    novaTarefa.Id = proximoId++;
    novaTarefa.DataDeCriacao = DateTime.Now;
    novaTarefa.Concluido = false;
    
    tarefas.Add(novaTarefa);
    
    return Results.Created($"/tarefa/{novaTarefa.Id}", novaTarefa);
});

app.MapDelete("/tarefas/${id:int}", (int id) =>
{
    var tarefaEncontrada = tarefas.FirstOrDefault(t => t.Id == id);
    if (tarefaEncontrada == null) return Results.NotFound("Tarefa inexistente");

    if (tarefaEncontrada != null)
    {
        tarefas.Remove(tarefaEncontrada);
    }
    return Results.NoContent();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();