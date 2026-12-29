using AdoNetCore.AseClient;
using Coopad.Administration.Api.Data;
using Coopad.Administration.Api.DTOs.Requests;
using Coopad.Administration.Api.DTOs.Responses;
using Coopad.Administration.Api.Infrastructure.Database;
using Coopad.Administration.Api.Models;
using Coopad.Administration.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Coopad.Administration.Api.Repositories
{
    public class CashFlowProjectionRepository : ICashFlowProjectionRepository
    {
        private readonly SecurityDbContext _context;
        private readonly IAseConnectionFactory _connectionFactory;

        public CashFlowProjectionRepository(SecurityDbContext context, IAseConnectionFactory connectionFactory)
        {
            _context = context;
            _connectionFactory = connectionFactory;
        }




        public async Task<List<CashFlowProjection>> GetAllAsync(
            int anio,
            int mes,
            int semana,
            string tipo,
            CancellationToken cancellationToken = default)
        {
            return await _context.CashFlowProjections
                .AsNoTracking()
                .Where(x =>
                    x.Anio == anio &&
                    x.Mes == mes &&
                    x.Semana == semana &&
                    x.Tipo == tipo)
                
                .OrderBy(x => x.Semana)
                .ThenBy(x => x.Tipo)
                .ToListAsync(cancellationToken);
        }



        public async Task<List<CashFlowProjection>> GetAllAsyncNDTipo(
           int anio,
           int mes,
           int semana,

           CancellationToken cancellationToken = default)
        {
            return await _context.CashFlowProjections
                .AsNoTracking()
                .Where(x =>
                    x.Anio == anio &&
                    x.Mes == mes &&
                    x.Semana == semana
                   )

                .OrderBy(x => x.Semana)
                .ToListAsync(cancellationToken);
        }






        public async Task<CashFlowProjection?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.CashFlowProjections
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);
        }


        public async Task<CashFlowProjection> CreateAsync(
            CashFlowProjection projection,
            CancellationToken cancellationToken = default)
        {
            await _context.CashFlowProjections.AddAsync(
                projection,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return projection;
        }

        public async Task<CashFlowProjection> UpdateAsync(
            CashFlowProjection projection,
            CancellationToken cancellationToken = default)
        {
            _context.CashFlowProjections.Update(projection);

            await _context.SaveChangesAsync(cancellationToken);

            return projection;
        }




        public async Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var projection = await _context.CashFlowProjections
                .FirstOrDefaultAsync(
                    x => x.Id == id,
                    cancellationToken);

            if (projection is null)
            {
                return false;
            }

            _context.CashFlowProjections.Remove(projection);

            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }


        public async Task<CashFlowProjection?> GetByParametersAsync(
        int anio,
        int mes,
        int semana,
        string tipoSaldo,
        string tipo,
        CancellationToken cancellationToken = default)
        {
            return await _context.CashFlowProjections
                .FirstOrDefaultAsync(
                    x =>
                        x.Anio == anio &&
                        x.Mes == mes &&
                        x.Semana == semana &&
                        x.TipoSaldo == tipoSaldo &&
                        x.Tipo == tipo,
                    cancellationToken);
        }







        private static AseParameter Money(string name, decimal? value)
        {
            return new AseParameter(name, AseDbType.Money)
            {
                Value = value.HasValue ? value.Value : DBNull.Value
            };
        }

        public async Task<List<CashFlowValues>> GetCashFlowValuesSP(CashFlowRequestDto request)
        {
            var result = new List<CashFlowValues>();

            using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "cob_credito_his..sp_flujo_caja_consolidado";
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new AseParameter("@i_tipo", AseDbType.VarChar) { Value = request.Tipo });

            // ---------- PLANIFICADO INGRESOS ----------
            command.Parameters.Add(Money("@i_planificado_dp", request.ProyeccionDp));
            command.Parameters.Add(Money("@i_planificado_pf", request.ProyeccionPf));
            command.Parameters.Add(Money("@i_planificado_spi", request.ProyeccionSpi));
            command.Parameters.Add(Money("@i_planificado_socios", request.ProyeccionSocios));
            command.Parameters.Add(Money("@i_planificado_pa", request.ProyeccionPa));
            command.Parameters.Add(Money("@i_planificado_ci", request.ProyeccionCancelacionInversiones));
            command.Parameters.Add(Money("@i_planificado_pe", request.ProyeccionPrestamosExternos));
            command.Parameters.Add(Money("@i_planificado_rc", request.ProyeccionRecuperacionCartera));

            // ---------- PLANIFICADO EGRESOS ----------
            command.Parameters.Add(Money("@i_planificado_dp_eg", request.ProyeccionDpEgreso));
            command.Parameters.Add(Money("@i_planificado_spi_eg", request.ProyeccionSpiEgreso));
            command.Parameters.Add(Money("@i_planificado_ai", request.ProyeccionActivacionInversiones));
            command.Parameters.Add(Money("@i_planificado_pc", request.ProyeccionPagosCredito));
            command.Parameters.Add(Money("@i_planificado_pr", request.ProyeccionProveedores));
            command.Parameters.Add(Money("@i_planificado_pp", request.ProyeccionCancelacionPf));
            command.Parameters.Add(Money("@i_planificado_pcp", request.ProyeccionCancelacionAporteSocios));
            command.Parameters.Add(Money("@i_planificado_pcc", request.ProyeccionColocacionCreditos));

            // ---------- VALORES MANUALES ----------
            command.Parameters.Add(Money("@i_saldo_ci", request.SaldoCancelacionInversiones));
            command.Parameters.Add(Money("@i_saldo_pe", request.SaldoPrestamosExternos));
            command.Parameters.Add(Money("@i_saldo_rc", request.SaldoRecuperacionCartera));
            command.Parameters.Add(Money("@i_saldo_ai", request.SaldoActivacionInversiones));
            command.Parameters.Add(Money("@i_saldo_pc", request.SaldoPagosCredito));
            command.Parameters.Add(Money("@i_saldo_pr", request.SaldoProveedores));
            command.Parameters.Add(Money("@i_saldo_pp", request.SaldoCancelacionPf));
            command.Parameters.Add(Money("@i_saldo_pcp", request.SaldoCancelacionAporteSocios));
            command.Parameters.Add(Money("@i_saldo_pcc", request.SaldoColocacionCreditos));

            // ---------- SALDO INICIAL INGRESOS ----------
            command.Parameters.Add(Money("@i_saldo_inicial_dp", request.SaldoInicialDp));
            command.Parameters.Add(Money("@i_saldo_inicial_pf", request.SaldoInicialPf));
            command.Parameters.Add(Money("@i_saldo_inicial_spi", request.SaldoInicialSpi));
            command.Parameters.Add(Money("@i_saldo_inicial_socios", request.SaldoInicialSocios));
            command.Parameters.Add(Money("@i_saldo_inicial_pa", request.SaldoInicialPa));
            command.Parameters.Add(Money("@i_saldo_inicial_ci", request.SaldoInicialCancelacionInversiones));
            command.Parameters.Add(Money("@i_saldo_inicial_pe", request.SaldoInicialPrestamosExternos));
            command.Parameters.Add(Money("@i_saldo_inicial_rc", request.SaldoInicialRecuperacionCartera));

            // ---------- SALDO INICIAL EGRESOS ----------
            command.Parameters.Add(Money("@i_saldo_inicial_dp_eg", request.SaldoInicialDpEgreso));
            command.Parameters.Add(Money("@i_saldo_inicial_spi_eg", request.SaldoInicialSpiEgreso));
            command.Parameters.Add(Money("@i_saldo_inicial_ai", request.SaldoInicialActivacionInversiones));
            command.Parameters.Add(Money("@i_saldo_inicial_pc", request.SaldoInicialPagosCredito));
            command.Parameters.Add(Money("@i_saldo_inicial_pr", request.SaldoInicialProveedores));
            command.Parameters.Add(Money("@i_saldo_inicial_pp", request.SaldoInicialCancelacionPf));
            command.Parameters.Add(Money("@i_saldo_inicial_pcp", request.SaldoInicialCancelacionAporteSocios));
            command.Parameters.Add(Money("@i_saldo_inicial_pcc", request.SaldoInicialColocacionCreditos));


            command.Parameters.Add(new AseParameter("@i_fecha_ini", request.FechaInicio));
            command.Parameters.Add(new AseParameter("@i_fecha_fin", request.FechaFin));

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Add(new CashFlowValues
                {
                    tipo = reader["tipo"]?.ToString()?.Trim() ?? "",
                    codigo = reader["codigo"] is DBNull ? 0 : Convert.ToInt32(reader["codigo"]),
                    descripcion = reader["descripcion"]?.ToString()?.Trim() ?? "",
                    saldoInicial = reader["saldoInicial"] is DBNull ? 0 : Convert.ToDecimal(reader["saldoInicial"]),
                    proyectado = reader["proyectado"] is DBNull ? 0 : Convert.ToDecimal(reader["proyectado"]),
                    valor = reader["valor"] is DBNull ? 0 : Convert.ToDecimal(reader["valor"]),
                    variacion = reader["variacion"] is DBNull ? 0 : Convert.ToDecimal(reader["variacion"]),
                    variacionPorcentual = reader["variacion_porcentual"] is DBNull ? 0 : Convert.ToDecimal(reader["variacion_porcentual"])
                });
            }

            return result;
        }



        public async Task CreateDateAsync(
            List<CreateCashFlowDateRequest> request, 
            CancellationToken cancellationToken = default)
        {
            foreach (var item in request)
            {
                FechasRango? fecha;

                if (item.Id.HasValue)
                {
                    fecha = await _context.FechasRango
                        .FirstOrDefaultAsync(x => x.Id == item.Id.Value);

                    if (fecha == null)
                    {
                        throw new KeyNotFoundException(
                            $"No existe el registro con Id {item.Id.Value}.");
                    }


                    fecha.Anio = item.Anio;
                    fecha.Mes = item.Mes;
                    fecha.FechaInicio = item.FechaInicio;
                    fecha.FechaFin = item.FechaFin;
                    fecha.Semana = item.Semana;
                }
                else
                {

                    fecha = new FechasRango
                    {
                        Anio = item.Anio,
                        Mes = item.Mes,
                        FechaInicio = item.FechaInicio,
                        FechaFin = item.FechaFin,
                        Semana = item.Semana
                    };

                    await _context.FechasRango.AddAsync(fecha);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }


        public async Task<List<FechasRango>> GetDatesAsync(
        int anio,
        int mes,
        CancellationToken cancellationToken = default)
        {
            var fechas = await _context.FechasRango
                .Where(x => x.Anio == anio && x.Mes == mes)
                .ToListAsync(cancellationToken);

            return fechas;
        }

        public async Task<FechasCashFlow?> GetDatesCoreMovAsync(int anio, int mes, int semana, CancellationToken cancellationToken = default)
        {
            var fechas = await _context.FechasRango
                .Where(x => x.Anio == anio && x.Mes == mes && x.Semana == semana)
                .FirstOrDefaultAsync(cancellationToken);

            if (fechas != null) {
                var fechasObject = new FechasCashFlow
                {

                    FechaInicio = fechas.FechaInicio,
                    FechaFin = fechas.FechaFin,

                };

                return fechasObject;

            }

            return null;


        }

    }
}
