using AdoNetCore.AseClient;
using Coopad.Administration.Api.Data;
using Coopad.Administration.Api.DTOs.Responses;
using Coopad.Administration.Api.Infrastructure.Database;
using Coopad.Administration.Api.Models;
using Coopad.Administration.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Connections;
using System.Data;

namespace Coopad.Administration.Api.Repositories
{
    public class ProvisionsRepository : IProvisionsRepository
    {

        private readonly IAseConnectionFactory _connectionFactory;

        public ProvisionsRepository(IAseConnectionFactory connectionFactory)
        {

            _connectionFactory = connectionFactory;
        }


        public async Task<List<Provisions>> getProvisions(string c2_1, string c2_2, string tipo)
        {


            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using var command = connection.CreateCommand();


            command.CommandText = "cob_credito_his..sp_provisions_admin_web";
            command.CommandType = CommandType.StoredProcedure;


            command.Parameters.Add(new AseParameter("@i_tipo", tipo));
            command.Parameters.Add(new AseParameter("@i_c02_1", c2_1));
            command.Parameters.Add(new AseParameter("@i_c02_2", c2_2));


            List<Provisions> result = new List<Provisions>();

            using var reader = command.ExecuteReader();



            if (tipo == "CALIFICACION")
            {

                while (reader.Read())
                {
                    var item = new Provisions
                    {

                        identificador = reader["Calificacion"]?.ToString()?.Trim() ?? "",
                        saldo_estructura_c02_1 = reader["Primera C02"] is null ? 0 : Convert.ToDecimal(reader["Primera C02"]),
                        saldo_estructura_c02_2 = reader["Segunda C02"] is null ? 0 : Convert.ToDecimal(reader["Segunda C02"]),
                        dferencia_estructuras = reader["Diferencia"] is null ? 0 : Convert.ToDecimal(reader["Diferencia"]),

                    };

                    result.Add(item);

                }
            }
            else
            {

                while (reader.Read())
                {
                    var item = new Provisions
                    {

                        identificador = reader["Calificacion"]?.ToString()?.Trim() ?? "",
                        oficina = reader["Oficina"]?.ToString()?.Trim() ?? "",
                        saldo_estructura_c02_1 = reader["Primera C02"] is null ? 0 : Convert.ToDecimal(reader["Primera C02"]),
                        saldo_estructura_c02_2 = reader["Segunda C02"] is null ? 0 : Convert.ToDecimal(reader["Segunda C02"]),
                        dferencia_estructuras = reader["Diferencia"] is null ? 0 : Convert.ToDecimal(reader["Diferencia"]),

                    };

                    result.Add(item);

                }

            }

            return result;
        }




        public async Task<List<ReporteCarteraLínea>> getCarteraLinea()
        {
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            using (var command = connection.CreateCommand())
            {
                command.CommandText = "cob_cartera..sp_saldo_cca_linea_adminis";
                command.CommandType = CommandType.StoredProcedure;

                command.CommandTimeout = 300;

                command.ExecuteNonQuery();
            }

            using var commandSelect = connection.CreateCommand();

            commandSelect.CommandText = @"SELECT * FROM cob_cartera..ca_reporte_cartera_linea";

            commandSelect.CommandType = CommandType.Text;

            List<ReporteCarteraLínea> result = new List<ReporteCarteraLínea>();

            using var reader = commandSelect.ExecuteReader();

            while (reader.Read())
            {
                var item = new ReporteCarteraLínea
                {
                    cliente = reader["socio"]?.ToString()?.Trim() ?? "",
                    nombre = reader["nombre"]?.ToString()?.Trim() ?? "",
                    operacion = reader["operacion"]?.ToString()?.Trim() ?? "",
                    sector = reader["sector"]?.ToString()?.Trim() ?? "",
                    oficina = reader["oficina"]?.ToString()?.Trim() ?? "",
                    estado = reader["descripcion"]?.ToString()?.Trim() ?? "",
                    saldo_cap = reader["saldo_cap"] is null ? 0 : Convert.ToDecimal(reader["saldo_cap"]),
                    saldo_cap_vig = reader["saldo_vig"] is null ? 0 : Convert.ToDecimal(reader["saldo_vig"]),
                    saldo_cap_no_dev = reader["saldo_no_devenga"] is null ? 0 : Convert.ToDecimal(reader["saldo_no_devenga"]),
                    saldo_cap_ven = reader["saldo_vencido"] is null ? 0 : Convert.ToDecimal(reader["saldo_vencido"]),
                    saldo_cap_cas = reader["saldo_castigado"] is null ? 0 : Convert.ToDecimal(reader["saldo_castigado"]),
                    saldo_cap_atrasado = reader["total_atrasado"] is null ? 0 : Convert.ToDecimal(reader["total_atrasado"]),
                    dias_mora = reader["dias_mora"] is DBNull ? 0 : Convert.ToInt32(reader["dias_mora"]),
                    fecha_desemblso = reader["fecha_desembolso"]?.ToString()?.Trim() ?? "",
                    cuota_vencida = reader["cuota_vencida"] is null ? 0 : Convert.ToDecimal(reader["cuota_vencida"]),
                    calificacion = reader["calificacion"]?.ToString()?.Trim() ?? "",

                };

                result.Add(item);
            }

            return result;




        }


    }
}
