using Microsoft.AspNetCore.Mvc;
using System;
using NidusFront.Models;
using NidusFront.DAOs;

namespace NidusFront.Controllers
{
    public class IotController : Controller
    {
        private readonly TelemetriaDAO _dao;

        public IotController()
        {
            _dao = new TelemetriaDAO();
        }

        // =========================================================================
        // ENDPOINT 1: Recebe dados diretos do hardware (POST simples)
        // URL: POST https://seusite.com/Iot/ReceberDados
        // Body esperado:
        // {
        //   "IdIncubadora": 1,
        //   "TemperaturaLida": 37.5,
        //   "UmidadeLida": 65,
        //   "LuminosidadeLida": 30
        // }
        // =========================================================================
        [HttpPost]
        public IActionResult ReceberDados([FromBody] TelemetriaViewModel model)
        {
            try
            {
                if (model == null || model.IdIncubadora == 0)
                    return BadRequest(new { erro = "Dados inválidos ou IdIncubadora ausente." });

                if (model.DataHoraRegistro == DateTime.MinValue)
                    model.DataHoraRegistro = DateTime.Now;

                _dao.Insert(model);

                return Ok(new { sucesso = true, mensagem = "Leitura gravada com sucesso!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Falha no servidor.", detalhe = ex.Message });
            }
        }

        // =========================================================================
        // ENDPOINT 2: Recebe notificação do FIWARE Orion (POST via Subscription)
        // URL: POST https://seusite.com/Iot/ReceberFiware
        //
        // *** ATENÇÃO: Preencher os campos abaixo conforme o JSON real do FIWARE ***
        // Quando o colega trouxer o formato exato do payload, ajuste os campos
        // da classe FiwareEntidade em TelemetriaViewModel.cs e mapeie aqui.
        // =========================================================================
        [HttpPost]
        public IActionResult ReceberFiware([FromBody] FiwarePayload payload)
        {
            try
            {
                if (payload?.data == null || payload.data.Length == 0)
                    return BadRequest(new { erro = "Payload FIWARE vazio ou inválido." });

                foreach (var entidade in payload.data)
                {
                    // *** AJUSTAR O MAPEAMENTO ABAIXO CONFORME O JSON REAL ***
                    var telemetria = new TelemetriaViewModel
                    {
                        // Exemplo: IdIncubadora vem como atributo "idIncubadora" no JSON
                        IdIncubadora = Convert.ToInt32(entidade.idIncubadora?.Value ?? 0),
                        TemperaturaLida = Convert.ToDecimal(entidade.temperatura?.Value ?? 0),
                        UmidadeLida = Convert.ToInt32(entidade.umidade?.Value ?? 0),
                        LuminosidadeLida = Convert.ToInt32(entidade.luminosidade?.Value ?? 0),
                        DataHoraRegistro = DateTime.Now
                    };

                    if (telemetria.IdIncubadora == 0) continue;

                    _dao.Insert(telemetria);
                }

                return Ok(new { sucesso = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = "Falha ao processar FIWARE.", detalhe = ex.Message });
            }
        }

        // =========================================================================
        // ENDPOINT 3: Polling — a view chama este endpoint a cada X segundos
        // URL: GET https://seusite.com/Iot/UltimaLeitura?idIncubadora=1
        // Retorna JSON com a leitura mais recente para atualizar os sensores na tela
        // =========================================================================
        [HttpGet]
        public IActionResult UltimaLeitura(int idIncubadora)
        {
            try
            {
                var leitura = _dao.UltimaLeitura(idIncubadora);
                if (leitura == null)
                    return NotFound(new { mensagem = "Nenhuma leitura encontrada." });

                return Json(new
                {
                    temperatura = leitura.TemperaturaLida,
                    umidade = leitura.UmidadeLida,
                    luminosidade = leitura.LuminosidadeLida,
                    status = leitura.StatusGeral,
                    dataHora = leitura.DataHoraRegistro.ToString("dd/MM/yyyy HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }

        // =========================================================================
        // ENDPOINT 4: Histórico completo para o gráfico da tela de monitoramento
        // URL: GET https://seusite.com/Iot/Historico?idIncubadora=1
        // =========================================================================
        [HttpGet]
        public IActionResult Historico(int idIncubadora)
        {
            try
            {
                var historico = _dao.ListarHistorico(idIncubadora);
                return Json(historico.Select(l => new
                {
                    temperatura = l.TemperaturaLida,
                    umidade = l.UmidadeLida,
                    luminosidade = l.LuminosidadeLida,
                    status = l.StatusGeral,
                    dataHora = l.DataHoraRegistro.ToString("HH:mm:ss")
                }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }
    }
}