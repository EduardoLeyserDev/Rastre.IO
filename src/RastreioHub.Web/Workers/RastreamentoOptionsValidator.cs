using Microsoft.Extensions.Options;
using RastreioHub.Application.Rastreamento;

namespace RastreioHub.Web.Workers;

/// <summary>
/// Impede subir em produção com intervalo menor que 2 h (o que poderia estourar o limite
/// da API de rastreio). Validado na inicialização: o app nem sobe com configuração errada.
/// </summary>
public sealed class RastreamentoOptionsValidator(IHostEnvironment ambiente) : IValidateOptions<RastreamentoOptions>
{
    public ValidateOptionsResult Validate(string? name, RastreamentoOptions options)
    {
        var erros = new List<string>();

        if (options.IntervaloCiclo <= TimeSpan.Zero)
            erros.Add("Rastreamento:IntervaloCiclo deve ser maior que zero.");
        if (options.IntervaloConsulta <= TimeSpan.Zero)
            erros.Add("Rastreamento:IntervaloConsulta deve ser maior que zero.");
        if (options.TamanhoLote <= 0)
            erros.Add("Rastreamento:TamanhoLote deve ser maior que zero.");
        if (ambiente.IsProduction() && options.IntervaloConsulta < RastreamentoOptions.IntervaloMinimoProducao)
            erros.Add($"Em produção, Rastreamento:IntervaloConsulta deve ser de pelo menos {RastreamentoOptions.IntervaloMinimoProducao}.");

        return erros.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(erros);
    }
}
