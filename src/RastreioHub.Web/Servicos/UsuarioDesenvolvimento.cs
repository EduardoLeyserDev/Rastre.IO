using Microsoft.Extensions.Options;
using RastreioHub.Application.Abstracoes;

namespace RastreioHub.Web.Servicos;

public sealed class UsuarioDesenvolvimentoOptions
{
    public const string Secao = "UsuarioDesenvolvimento";

    public string Id { get; set; } = "usuario-dev";
    public string Nome { get; set; } = "Dev";
}

/// <summary>
/// Fase 1: todo mundo é o mesmo usuário fixo. Na fase 3 esta classe é trocada por uma que lê
/// o usuário logado (Identity); como os serviços só conhecem <see cref="IUsuarioAtual"/>, nada mais muda.
/// </summary>
public sealed class UsuarioDesenvolvimento(IOptions<UsuarioDesenvolvimentoOptions> opcoes) : IUsuarioAtual
{
    public string UsuarioId => opcoes.Value.Id;
    public string Nome => opcoes.Value.Nome;
}
