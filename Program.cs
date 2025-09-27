using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(Options => Options.UseSqlite("Data Source=app.db"));
var app = builder.Build();

// Get Listar todos os produtos
app.MapGet("/produtos", (AppDbContext db) =>
{
     return Results.Ok(db.Produtos.ToList());
});

//Get que busca por ID
app.MapGet("/produtos/{id}", (int id, AppDbContext db) =>
{
    var produto = db.Produtos.Find(id);
    return produto != null ? Results.Ok(produto) : Results.NotFound(); //if ternario
});

//Post Criar um novo produto
app.MapPost("/produtos", (Produto produto, AppDbContext db) =>
{
    db.Produtos.Add(produto);
    db.SaveChanges();
    return Results.Created($"/produtos/{produto.Id}", produto);
});

//Delete para deletar um produto
app.MapDelete("/produtos/{id}", (int id, AppDbContext db) =>
{
    var produto = db.Produtos.Find(id);
    if (produto == null) return Results.NotFound();
    db.Produtos.Remove(produto);
    db.SaveChanges();
    return Results.NoContent();
});

//Put para atualizar um produto
app.MapPut("/produtos/{id}", (int id, Produto updatedProduto, AppDbContext db) =>
{
    var produto = db.Produtos.Find(id);
    if (produto == null) return Results.NotFound();
    produto.Nome = updatedProduto.Nome;
    produto.Preco = updatedProduto.Preco;
    produto.Estoque = updatedProduto.Estoque;
    produto.Descricao = updatedProduto.Descricao;
    db.SaveChanges();
    return Results.NoContent();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();



app.Run();

