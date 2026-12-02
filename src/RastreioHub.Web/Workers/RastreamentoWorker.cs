using Microsoft.Extensions.Options;
using RastreioHub.Application.Rastreamento;

namespace RastreioHub.Web.Workers;

/// <summary>
/// Acorda a cada <see cref="RastreamentoOptions.IntervaloCiclo"/> e pede ao processador para
/// consultar as encomendas vencidas. Roda dentro do próprio app web (sem serviço separado).
/// </summary>
public sealed class RastreamentoWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<RastreamentoOptions> opcoes,
    ILogger<RastreamentoWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = opcoes.Value;
        if (!config.Habilitado)
        {
            logger.LogInformation("Worker de rastreamento desabilitado por configuração.");
            return;
        }

        logger.LogInformation(
            "Worker de rastreamento iniciado: ciclo a cada {Ciclo}, consulta por encomenda a cada {Intervalo}.",
            config.IntervaloCiclo, config.IntervaloConsulta);

        using var timer = new PeriodicTimer(config.IntervaloCiclo);
        do
        {
            try
            {
                // Um escopo por ciclo: os serviços scoped (processador, provedor) não vivem para sempre.
                await using var scope = scopeFactory.CreateAsyncScope();
                var processador = scope.ServiceProvider.GetRequiredService<IProcessadorRastreamento>();
                var consultadas = await processador.ProcessarPendentesAsync(stoppingToken);

                if (consultadas > 0)
                    logger.LogDebug("Ciclo do worker: {Quantidade} encomenda(s) consultada(s).", consultadas);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Banco fora do ar, por exemplo: registra e tenta de novo no próximo ciclo.
                logger.LogError(ex, "Erro no ciclo do worker de rastreamento; tentando de novo no próximo ciclo.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false));
    }
}
