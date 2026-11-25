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

        public ProvisionsRepository(IAseConnectionFactory connectionFactory) { 
        
        _connectionFactory = connectionFactory;
        }


        public async Task<List<Provisions>> getProvisions(string c2_1, string c2_2, string tipo){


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
            else {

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

    }
}
