using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDataContext>();

var app = builder.Build();

app.MapGet("/", () => "João Pedro Rosul Wojcik");

app.MapPost("api/imc/cadastrar", ([FromServices] AppDataContext ctx, [FromBody] Pessoa pessoa) =>
{

    pessoa.IMC = pessoa.Peso / (pessoa.Altura * pessoa.Altura);

    if (pessoa.IMC < 18.5){
        pessoa.Classificacao = "Magreza";
    } else if (pessoa.IMC < 25){
        pessoa.Classificacao = "Normal";
    } else if (pessoa.IMC < 30){
        pessoa.Classificacao = "Sobrepeso";
    } else if (pessoa.IMC < 35){
        pessoa.Classificacao = "Obesidade I";
    } else if (pessoa.IMC < 40){
        pessoa.Classificacao = "Obesidade II";
    } else if (pessoa.IMC >= 40){
        pessoa.Classificacao = "Obesidade III";
    }

    ctx.Pessoas.Add(pessoa);
    ctx.SaveChanges();
    return Results.Created("", pessoa);
});

app.MapGet("api/imc/listar", ([FromServices] AppDataContext ctx) =>
{
    if (ctx.Pessoas.Any()){
        return Results.Ok(ctx.Pessoas.ToList());
    }
    return Results.NotFound(("Nenhuma pessoa encontrada"));
});

app.MapGet("api/imc/listarporstatus/{Classificacao}", ([FromServices] AppDataContext ctx, [FromRoute] string Classificacao) =>
{
    return Results.Ok(ctx.Pessoas.Where(x => x.Classificacao == Classificacao));
});

app.MapPut("api/imc/alterar/{id}", ([FromServices] AppDataContext ctx, [FromBody] Pessoa pessoaAlterada, [FromRoute] int Id) =>
{
    Pessoa? pessoaEncontrada = ctx.Pessoas.Find(Id);

    if (pessoaEncontrada is null){
        return Results.NotFound("Nenhuma pessoa encontrada");
    }

    pessoaEncontrada.Altura = pessoaAlterada.Altura;
    pessoaEncontrada.Peso = pessoaAlterada.Peso;

    pessoaEncontrada.IMC = pessoaEncontrada.Peso / (pessoaEncontrada.Altura * pessoaEncontrada.Altura);

    if (pessoaEncontrada.IMC < 18.5){
        pessoaEncontrada.Classificacao = "Magreza";
    } else if (pessoaEncontrada.IMC < 25){
        pessoaEncontrada.Classificacao = "Normal";
    } else if (pessoaEncontrada.IMC < 30){
        pessoaEncontrada.Classificacao = "Sobrepeso";
    } else if (pessoaEncontrada.IMC < 35){
        pessoaEncontrada.Classificacao = "Obesidade I";
    } else if (pessoaEncontrada.IMC < 40){
        pessoaEncontrada.Classificacao = "Obesidade II";
    } else if (pessoaEncontrada.IMC >= 40){
        pessoaEncontrada.Classificacao = "Obesidade III";
    }

    ctx.Pessoas.Update(pessoaEncontrada);
    ctx.SaveChanges();
    return Results.Ok(pessoaEncontrada);
});

app.Run();
