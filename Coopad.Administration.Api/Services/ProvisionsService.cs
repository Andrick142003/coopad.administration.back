using ClosedXML.Excel;
using Coopad.Administration.Api.Models;
using Coopad.Administration.Api.Repositories.Interfaces;
using Coopad.Administration.Api.Services.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Coopad.Administration.Api.Services
{
    public class ProvisionsService : IProvisionsService
    {


        private readonly IProvisionsRepository _repository;



        public ProvisionsService(IProvisionsRepository repository)
        {

            _repository = repository;

        }


        public async Task<List<Provisions>> getProvisions(string c2_1, string c2_2, string tipo)
        {


            var provisions = await _repository.getProvisions(c2_1, c2_2, tipo);


            return provisions;


        }

        public async Task<byte[]> exportarReporteCartera()
        {

            var datos = await _repository.getCarteraLinea();

            if (datos == null || datos.Count == 0)
                throw new Exception("No existen registros para exportar.");

            using var workbook = new XLWorkbook();

            var worksheet = workbook.Worksheets.Add("Cartera");

            string[] encabezados =
            {
            "CLIENTE",
            "NOMBRE",
            "OPERACION",
            "SECTOR",
            "OFICINA",
            "ESTADO",
            "SALDO_CAP",
            "SALDO_CAP_VIG",
            "SALDO_CAP_NO_DEV",
            "SALDO_CAP_VEN",
            "SALDO_CAP_CAS",
            "SALDO_ATRASADO",
            "DIAS_MORA",
            "FECHA_DESEMBOLSO",
            "CUOTA_VENCIDA",
            "CALIFICACION"
        };

            for (int i = 0; i < encabezados.Length; i++)
            {
                worksheet.Cell(1, i + 1).Value = encabezados[i];
            }

            var header = worksheet.Range(1, 1, 1, 16);

            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightBlue;
            header.Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            int fila = 2;

            foreach (var item in datos)
            {
                worksheet.Cell(fila, 1).Value = item.cliente;
                worksheet.Cell(fila, 2).Value = item.nombre;
                worksheet.Cell(fila, 3).Value = item.operacion;
                worksheet.Cell(fila, 4).Value = item.sector;
                worksheet.Cell(fila, 5).Value = item.oficina;
                worksheet.Cell(fila, 6).Value = item.estado;

                worksheet.Cell(fila, 7).Value = item.saldo_cap;
                worksheet.Cell(fila, 8).Value = item.saldo_cap_vig;
                worksheet.Cell(fila, 9).Value = item.saldo_cap_no_dev;
                worksheet.Cell(fila, 10).Value = item.saldo_cap_ven;
                worksheet.Cell(fila, 11).Value = item.saldo_cap_cas;
                worksheet.Cell(fila, 12).Value = item.saldo_cap_atrasado;
                worksheet.Cell(fila, 13).Value = item.dias_mora;
                worksheet.Cell(fila, 14).Value = item.fecha_desemblso;

                /*  if (item.fecha_desembolso.HasValue)
                  {
                      worksheet.Cell(fila, 14).Value =
                          item.fecha_desembolso.Value;

                      worksheet.Cell(fila, 14)
                          .Style.DateFormat.Format = "dd/MM/yyyy";
                  }
                */
                worksheet.Cell(fila, 15).Value = item.cuota_vencida;
                worksheet.Cell(fila, 16).Value = item.calificacion;

                fila++;
            }

            worksheet.Range(2, 7, fila - 1, 12)
                .Style.NumberFormat.Format = "#,##0.00";

            worksheet.Range(2, 15, fila - 1, 15)
                .Style.NumberFormat.Format = "#,##0.00";

            worksheet.Columns().AdjustToContents();

            worksheet.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            return stream.ToArray();


        }




    }
}
