using RastreioHub.Application.Abstracoes;
using RastreioHub.Application.Rastreamento;

namespace RastreioHub.Web.Ui;

/// <summary>
/// Um por circuito (aba aberta). Junta duas fontes de "algo mudou, recarregue":
/// o worker (via <see cref="CanalAtualizacoes"/>, filtrado pelo usuário desta aba) e as
/// ações feitas na própria tela (cadastrar, arquivar, excluir).
/// </summary>
public sealed class AtualizacoesDoUsuario : IDisposable
{
    private readonly CanalAtualizacoes _canal;
    private readonly string _usuarioId;

    public AtualizacoesDoUsuario(CanalAtualizacoes canal, IUsuarioAtual usuario)
    {
        _canal = canal;
        _usuarioId = usuario.UsuarioId;
        _canal.EncomendasAtualizadas += AoAtualizarNoWorker;
    }

    /// <summary>Disparado fora da thread do Blazor: quem assina deve usar InvokeAsync.</summary>
    public event Func<Task>? Mudou;

    public Task NotificarAsync()
    {
        // Invocar um evento Func<Task> direto só aguardaria o último assinante.
        var assinantes = Mudou?.GetInvocationList().Cast<Func<Task>>() ?? [];
        return Task.WhenAll(assinantes.Select(assinante => assinante()));
    }

    private void AoAtualizarNoWorker(string usuarioId)
    {
        if (usuarioId == _usuarioId)
            _ = NotificarAsync();
    }

    // Sem isto, o singleton CanalAtualizacoes manteria cada circuito fechado vivo na memória.
    public void Dispose() => _canal.EncomendasAtualizadas -= AoAtualizarNoWorker;
}
