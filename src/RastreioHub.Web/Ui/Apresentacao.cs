using System.Globalization;
using RastreioHub.Application.Comum;
using RastreioHub.Application.Encomendas;
using RastreioHub.Domain.Enums;

namespace RastreioHub.Web.Ui;

/// <summary>
/// Como cada dado aparece na tela: rótulos, cores e textos de data.
/// Só formatação; as regras de negócio (progresso, "parada"...) vêm prontas da Application.
/// </summary>
/// <remarks>As classes do Tailwind ficam escritas por extenso aqui para o Tailwind encontrá-las ao gerar o CSS.</remarks>
public static class Apresentacao
{
    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static string Rotulo(this StatusEncomenda status) => status switch
    {
        StatusEncomenda.SemInformacao => "Sem informação",
        StatusEncomenda.AguardandoPostagem => "Aguardando postagem",
        StatusEncomenda.Postado => "Postado",
        StatusEncomenda.EmTransito => "Em trânsito",
        StatusEncomenda.Fiscalizacao => "Fiscalização",
        StatusEncomenda.SaiuParaEntrega => "Saiu para entrega",
        StatusEncomenda.Entregue => "Entregue",
        StatusEncomenda.Problema => "Problema",
        StatusEncomenda.Devolvido => "Devolvido",
        _ => status.ToString()
    };

    public static string ClassesSelo(this StatusEncomenda status) => status switch
    {
        StatusEncomenda.AguardandoPostagem => "bg-[#f4f4f6] text-[#5f6370]",
        StatusEncomenda.Postado => "bg-[#fff3dd] text-[#9b630d]",
        StatusEncomenda.EmTransito => "bg-[#eaf2ff] text-[#2864dc]",
        StatusEncomenda.Fiscalizacao => "bg-[#fdf0e6] text-[#b4570f]",
        StatusEncomenda.SaiuParaEntrega => "bg-[#f0edff] text-[#664bd8]",
        StatusEncomenda.Entregue => "bg-[#e8f8ef] text-[#17834b]",
        StatusEncomenda.Problema => "bg-[#fdecec] text-[#c4362c]",
        StatusEncomenda.Devolvido => "bg-[#fdecec] text-[#c4362c]",
        _ => "bg-[#f0f1f4] text-[#6b6f7b]"
    };

    public static string ClassesBarra(this StatusEncomenda status) => status switch
    {
        StatusEncomenda.Entregue => "bg-[#3ca06d]",
        StatusEncomenda.Problema or StatusEncomenda.Devolvido => "bg-[#e0524a]",
        _ => "bg-primaria"
    };

    public static string ClassesIconeLocal(this StatusEncomenda status) => status switch
    {
        StatusEncomenda.Entregue => "text-[#2d9662]",
        StatusEncomenda.Problema or StatusEncomenda.Devolvido => "text-[#c4362c]",
        _ => "text-primaria"
    };

    /// <summary>Marca da loja no card: letra e cores.</summary>
    public static (string Letra, string Classes) Marca(this Loja loja) => loja switch
    {
        Loja.Amazon => ("a", "bg-[#161616] text-white"),
        Loja.MercadoLivre => ("M", "bg-[#ffe600] text-[#262626]"),
        Loja.Shopee => ("S", "bg-[#ee4d2d] text-white"),
        Loja.AliExpress => ("A", "bg-[#e62e04] text-white"),
        Loja.Shein => ("S", "bg-[#222222] text-white"),
        _ => ("", "bg-primaria-suave text-primaria")
    };

    /// <summary>"Chega hoje", "Chega amanhã", "Previsão: 25 jun.", "Entregue em 18 jun." ou "Sem previsão".</summary>
    public static string TextoPrevisao(this EncomendaResumo e, DateTimeOffset agoraUtc)
    {
        if (e.Status == StatusEncomenda.Entregue && e.UltimoEventoEm is { } entregueEm)
            return $"Entregue em {DiaMes(entregueEm.ParaBrasilia())}";
        if (e.Status == StatusEncomenda.Devolvido)
            return "Devolvido ao remetente";
        if (e.PrevisaoEntrega is not { } previsao)
            return "Sem previsão";

        var hoje = DateOnly.FromDateTime(agoraUtc.ParaBrasilia().DateTime);
        return (previsao.DayNumber - hoje.DayNumber) switch
        {
            0 => "Chega hoje",
            1 => "Chega amanhã",
            < 0 => $"Previsão era {DiaMes(previsao)}",
            _ => $"Previsão: {DiaMes(previsao)}"
        };
    }

    /// <summary>"Hoje, 08:42", "Ontem, 19:20" ou "18 jun., 14:32" (horário de Brasília).</summary>
    public static string TextoMomento(DateTimeOffset? momentoUtc, DateTimeOffset agoraUtc)
    {
        if (momentoUtc is not { } momento)
            return "Aguardando";

        var local = momento.ParaBrasilia();
        var dias = DateOnly.FromDateTime(agoraUtc.ParaBrasilia().DateTime).DayNumber - DateOnly.FromDateTime(local.DateTime).DayNumber;
        var hora = local.ToString("HH:mm", PtBr);

        return dias switch
        {
            0 => $"Hoje, {hora}",
            1 => $"Ontem, {hora}",
            _ => $"{DiaMes(local)}, {hora}"
        };
    }

    /// <summary>"Quarta-feira, 21 de junho".</summary>
    public static string DataPorExtenso(DateTimeOffset agoraUtc)
    {
        var texto = agoraUtc.ParaBrasilia().ToString("dddd, d 'de' MMMM", PtBr);
        return char.ToUpper(texto[0], PtBr) + texto[1..];
    }

    public static string DiasParado(this EncomendaResumo e, DateTimeOffset agoraUtc)
    {
        var desde = e.UltimoEventoEm ?? e.ConsultadoEm ?? agoraUtc;
        var dias = (int)(agoraUtc - desde).TotalDays;
        return dias >= 1 ? $"Parada há {dias} dias" : "Parada";
    }

    public static string Iniciais(string nome)
    {
        var partes = nome.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length switch
        {
            0 => "?",
            1 => partes[0][..Math.Min(2, partes[0].Length)].ToUpperInvariant(),
            _ => $"{partes[0][0]}{partes[^1][0]}".ToUpperInvariant()
        };
    }

    private static string DiaMes(DateTimeOffset data) => DiaMes(DateOnly.FromDateTime(data.DateTime));

    private static string DiaMes(DateOnly data) => data.ToString("d MMM", PtBr).TrimEnd('.') + ".";
}
