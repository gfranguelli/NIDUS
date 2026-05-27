using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using NidusFront.Models;

namespace NidusFront.DAOs
{
    public class TelemetriaDAO : PadraoDAO<TelemetriaViewModel>
    {
        protected override SqlParameter[] CreateParameters(TelemetriaViewModel model)
        {
            return new SqlParameter[]
            {
                new SqlParameter("Id", model.Id),
                new SqlParameter("IdIncubadora", model.IdIncubadora),
                // Se o dispositivo não enviar a data, o servidor assume o horário de chegada
                new SqlParameter("DataHoraRegistro", model.DataHoraRegistro == DateTime.MinValue ? DateTime.Now : model.DataHoraRegistro),
                new SqlParameter("TemperaturaLida", model.TemperaturaLida),
                new SqlParameter("UmidadeLida", model.UmidadeLida),
                new SqlParameter("LuminosidadeLida", model.LuminosidadeLida)
            };
        }

        public override void Insert(TelemetriaViewModel model)
        {
            string sql = "INSERT INTO Telemetria (IdIncubadora, DataHoraRegistro, TemperaturaLida, UmidadeLida, LuminosidadeLida) " +
                         "VALUES (@IdIncubadora, @DataHoraRegistro, @TemperaturaLida, @UmidadeLida, @LuminosidadeLida)";
            using (SqlConnection conexao = HelperDAO.GetConnection())
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.AddRange(CreateParameters(model));
                comando.ExecuteNonQuery();
            }
        }

        // Telemetria é apenas leitura/inserção — update e delete não se aplicam
        public override void Update(TelemetriaViewModel model) { }
        public override void Delete(int id) { }
        public override TelemetriaViewModel Select(int id) { return new TelemetriaViewModel(); }
        public override List<TelemetriaViewModel> List() { return new List<TelemetriaViewModel>(); }

        // =========================================================================
        // Busca as últimas 20 leituras para o gráfico histórico
        // =========================================================================
        public List<TelemetriaViewModel> ListarHistorico(int idIncubadora)
        {
            List<TelemetriaViewModel> lista = new List<TelemetriaViewModel>();
            string sql = "SELECT TOP 20 * FROM Telemetria WHERE IdIncubadora = @IdIncubadora ORDER BY DataHoraRegistro DESC";

            using (SqlConnection conexao = HelperDAO.GetConnection())
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("IdIncubadora", idIncubadora);
                using (SqlDataReader registro = comando.ExecuteReader())
                {
                    while (registro.Read())
                        lista.Add(MontarTelemetria(registro));
                }
            }

            // Inverte para o gráfico desenhar do mais antigo (esquerda) ao mais novo (direita)
            lista.Reverse();
            return lista;
        }

        // =========================================================================
        // Busca apenas a leitura mais recente de uma incubadora (para o polling da view)
        // =========================================================================
        public TelemetriaViewModel UltimaLeitura(int idIncubadora)
        {
            string sql = "SELECT TOP 1 * FROM Telemetria WHERE IdIncubadora = @IdIncubadora ORDER BY DataHoraRegistro DESC";

            using (SqlConnection conexao = HelperDAO.GetConnection())
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.AddWithValue("IdIncubadora", idIncubadora);
                using (SqlDataReader registro = comando.ExecuteReader())
                {
                    if (registro.Read())
                        return MontarTelemetria(registro);
                }
            }
            return null;
        }

        private TelemetriaViewModel MontarTelemetria(SqlDataReader registro)
        {
            return new TelemetriaViewModel
            {
                Id = Convert.ToInt32(registro["IdTelemetria"]),
                IdIncubadora = Convert.ToInt32(registro["IdIncubadora"]),
                DataHoraRegistro = Convert.ToDateTime(registro["DataHoraRegistro"]),
                TemperaturaLida = Convert.ToDecimal(registro["TemperaturaLida"]),
                UmidadeLida = Convert.ToInt32(registro["UmidadeLida"]),
                LuminosidadeLida = Convert.ToInt32(registro["LuminosidadeLida"])
            };
        }
    }
}