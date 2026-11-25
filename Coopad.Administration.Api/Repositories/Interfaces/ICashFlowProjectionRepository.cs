using Coopad.Administration.Api.DTOs.Requests;
using Coopad.Administration.Api.DTOs.Responses;
using Coopad.Administration.Api.Models;

namespace Coopad.Administration.Api.Repositories.Interfaces
{
    public interface ICashFlowProjectionRepository
    {
        Task<List<CashFlowProjection>> GetAllAsync(
          int anio,
          int mes,
          int semana,
          string tipo,
          CancellationToken cancellationToken = default);

        Task<CashFlowProjection?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<CashFlowProjection> CreateAsync(
            CashFlowProjection projection,
            CancellationToken cancellationToken = default);

        Task<CashFlowProjection?> UpdateAsync(
            CashFlowProjection projection,
            CancellationToken cancellationToken = default);


        Task<bool> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<CashFlowProjection?> GetByParametersAsync(
        int anio,
        int mes,
        int semana,
        string tipoSaldo,
        string tipo,
        CancellationToken cancellationToken = default);



        Task<List<CashFlowValues>> GetCashFlowValuesSP
            (
            decimal proyeccion_dp, 
            decimal proyeccion_pf,
            decimal proyeccion_spi,
            decimal proyeccion_socios, 
            decimal proyeccion_pa,
            decimal proyeccion_cancelacion_inversiones,
            decimal proyeccion_prestamos_externos,
            decimal proyeccion_activacion_inversiones,
            decimal proyeccion_pagos_credito,
            decimal proyeccion_recuperacion_cartera,
            decimal proyeccion_proveedores,
            decimal proyeccion_cancelacion_pf,
            decimal proyeccion_cancelacion_aporte_socios,
            decimal proyeccion_colocacion_creditos,


            decimal saldo_cancelacion_inversiones,
            decimal saldo_prestamos_externos,
            decimal saldo_activacion_inversiones,
            decimal saldo_pagos_credito,
            decimal saldo_recuperacion_cartera,
            decimal saldo_proveedores,
            decimal saldo_cancelacion_pf,
            decimal saldo_cancelacion_aporte_socios,
            decimal saldo_colocacion_creditos,
            string tipo,
            string fecha_inicio,
            string fecha_fin
            );


        Task CreateDateAsync(
            List<CreateCashFlowDateRequest> request,
            CancellationToken cancellationToken = default);



        Task<List<FechasRango>> GetDatesAsync(
        int anio,
        int mes,
        CancellationToken cancellationToken = default);


        Task<FechasCashFlow?> GetDatesCoreMovAsync(int anio, int mes, int semana, CancellationToken cancellationToken = default);

    }
}
