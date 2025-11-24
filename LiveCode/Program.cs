// See https://aka.ms/new-console-template for more information
using LiveCode;
using Newtonsoft.Json;

var reasons = new List<string>();
const string logPadrao = "Nivel de risco aumentado para {0}, por conta de {1}";

// entrada 
string json = @"
{
  ""operation_id"": ""OP_20250910_002"",
  ""origin"": ""Porto Alegre"",
  ""destiny"": ""Curitiba"",
  ""total_distance_km"": 700,
  ""cargo_type"": ""Eletrônicos Sensíveis"",
  ""total_cargo_value"": 65000.00,
  ""traffic_accident_year_history"": 7,
  ""route_weather_forecast"": ""Chuva Forte com Ventos"",
  ""has_insurance"": false
}";

// converter objeto
var solicitacao = JsonConvert.DeserializeObject<SolicitacaoTransporte>(json);

// avaliar riscos
var risco = AvaliarRiscos(solicitacao);

// retornar
Console.WriteLine(risco.ToString());
foreach (var reason in reasons)
{
    Console.WriteLine(reason);
}
Console.ReadKey();

RiscosEnum AvaliarRiscos(SolicitacaoTransporte solicitacao)
{
    var risco = RiscosEnum.Baixo;

    //Validar Regra 1
    risco = AvaliarRiscoPorTipoDeCarga(risco, solicitacao);

    //Validar Regra 2
    risco = AvaliarRiscosPorCondicoesClimaticas(risco, solicitacao.Route_Weather_Forecast);

    //Validar Regra 3
    risco = AvaliarRiscosPorHistoricoDeAcidentes(risco, solicitacao.Traffic_accident_year_history);

    //Validar Regra 4
    risco = AvaliarRiscorPorValorCargaESeguro(risco, solicitacao.Total_Cargo_Value, solicitacao.Has_Insurance);

    return risco;
}

RiscosEnum AvaliarRiscorPorValorCargaESeguro(RiscosEnum risco, double total_Cargo_Value, bool has_Insurance)
{
    if (total_Cargo_Value > 200000
        && !has_Insurance)
    {
        risco = RiscosEnum.Critico;
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Valor da carga acima de 200000 reais e sem seguro"));
        return risco;
    }

    return risco;
}

RiscosEnum AvaliarRiscosPorHistoricoDeAcidentes(RiscosEnum risco, int traffic_accident_year_history)
{
    if (traffic_accident_year_history > 10)
    {
        risco = AumentarNivelDeRisco(risco, 2);
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Mais de 10 acidentes no ultimo ano"));
        return risco;
    }

    if (traffic_accident_year_history > 5)
    {
        risco = AumentarNivelDeRisco(risco, 1);
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Mais de 5 acidentes no ultimo ano"));
        return risco;
    }

    return risco;
}

RiscosEnum AvaliarRiscosPorCondicoesClimaticas(RiscosEnum risco, string route_Weather_Forecast)
{
    if (string.Equals(route_Weather_Forecast, "Chuva Forte com Ventos"))
    {
        risco = AumentarNivelDeRisco(risco, 1);
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Chuva Forte com Ventos"));
        return risco;
    }

    if (string.Equals(route_Weather_Forecast, "Neve/Gelo"))
    {
        risco = AumentarNivelDeRisco(risco, 1);
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Neve/Gelo"));
        return risco;
    }

    return risco;
}

RiscosEnum AvaliarRiscoPorTipoDeCarga(RiscosEnum risco, SolicitacaoTransporte solicitacao)
{
    if (string.Equals(solicitacao.Cargo_Type, "Produtos Químicos Perigosos"))
    {
        risco = RiscosEnum.Alto;
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Produtos Quimicos Perigosos"));
        return risco;
    }

    if (string.Equals(solicitacao.Cargo_Type, "Alimentos Perecíveis")
        && solicitacao.Total_Distance_Km > 300)
    {
        risco = AumentarNivelDeRisco(risco, 1);
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Alimentos Perecíveis e Distancia maior que 300 kms"));
        return risco;
    }

    if (string.Equals(solicitacao.Cargo_Type, "Eletrônicos Sensíveis")
        && solicitacao.Total_Cargo_Value > 50000)
    {
        risco = AumentarNivelDeRisco(risco, 1);
        reasons.Add(string.Format(logPadrao, risco.ToString(), "Eletrônicos Sensíveis e Valor total da carga maior que 50000 Reais"));
        return risco;
    }

    return risco;
}

RiscosEnum AumentarNivelDeRisco (RiscosEnum riscoEnum, int nivel)
{
    if (riscoEnum == RiscosEnum.Critico) return riscoEnum;

    int risco = (int)riscoEnum + nivel;

    if(risco == 0)
        return RiscosEnum.Baixo;

    if (risco == 1)
        return RiscosEnum.Medio;

    if (risco == 2)
        return RiscosEnum.Alto;

    return RiscosEnum.Critico;
}