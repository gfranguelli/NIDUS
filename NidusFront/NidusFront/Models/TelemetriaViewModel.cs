using System;

namespace NidusFront.Models
{
    public class TelemetriaViewModel : PadraoViewModel
    {
        public int IdIncubadora { get; set; }
        public DateTime DataHoraRegistro { get; set; }
        public decimal TemperaturaLida { get; set; }
        public int UmidadeLida { get; set; }
        public int LuminosidadeLida { get; set; }

        // Calculado automaticamente com base nos limites do animal vinculado
        public string StatusGeral => CalcularStatus();

        private string CalcularStatus()
        {
            // Será expandido quando tivermos os limites do animal vinculado
            // Por enquanto usa faixas genéricas de temperatura
            if (TemperaturaLida < 35 || TemperaturaLida > 40) return "Crítico";
            if (TemperaturaLida < 36.5m || TemperaturaLida > 38.5m) return "Alerta";
            return "OK";
        }
    }

    // =========================================================================
    // MODELO DO PAYLOAD DO FIWARE (preencher com o colega quando tiver o JSON)
    // =========================================================================
    // O FIWARE Orion envia notificações no formato NGSI v2, parecido com isso:
    // {
    //   "data": [{
    //     "id": "Incubadora001",
    //     "type": "Incubadora",
    //     "temperatura": { "value": 37.5, "type": "Number" },
    //     "umidade":     { "value": 65,   "type": "Number" },
    //     "luminosidade":{ "value": 30,   "type": "Number" },
    //     "idIncubadora":{ "value": 1,    "type": "Number" }
    //   }]
    // }
    // Quando o colega confirmar o formato exato, preencha as propriedades abaixo:

    public class FiwareAtributo
    {
        public object Value { get; set; }
        public string Type { get; set; }
    }

    public class FiwareEntidade
    {
        // Preencher com os nomes exatos dos atributos que a incubadora envia
        public string Id { get; set; }
        public string Type { get; set; }

        // *** AJUSTAR OS NOMES ABAIXO CONFORME O JSON REAL DO FIWARE ***
        public FiwareAtributo temperatura { get; set; }
        public FiwareAtributo umidade { get; set; }
        public FiwareAtributo luminosidade { get; set; }
        public FiwareAtributo idIncubadora { get; set; }
    }

    public class FiwarePayload
    {
        public FiwareEntidade[] data { get; set; }
    }
}