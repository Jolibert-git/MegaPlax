import { Injectable } from '@angular/core';
import * as ExcelJS from 'exceljs';
import { WeightRecord } from '../../../../../models/model-weight';

@Injectable({
  providedIn: 'root',
})
export class WeightExcelService {
  async exportToExcel(record: WeightRecord): Promise<void> {
    const workbook = new ExcelJS.Workbook();

    workbook.creator = 'Megaplax S.R.L.';
    workbook.subject = 'Producción por hora en cortadora';
    workbook.title = 'Reporte de producción por hora';

    const worksheet = workbook.addWorksheet('Producción');

    // Number of hours depends on the shift.
    const hoursCount = record.shift === 'D' || record.shift === 'E' ? 12 : 8;

    // Columns: Cutter + Product + Hours + Average.
    const totalColumns = hoursCount + 3;

    // Column widths.
    worksheet.columns = [
      { width: 15 },
      { width: 20 },
      ...Array.from({ length: hoursCount }, () => ({ width: 13 })),
      { width: 15 },
    ];

    // Print setup.
    worksheet.pageSetup = {
      paperSize: 9,
      orientation: 'landscape',
      fitToPage: true,
      fitToWidth: 1,
      fitToHeight: 0,
      margins: {
        left: 0.25,
        right: 0.25,
        top: 0.5,
        bottom: 0.5,
        header: 0.2,
        footer: 0.2,
      },
    };

    // ==========================
    // HEADER
    // ==========================

    worksheet.mergeCells(1, 1, 1, totalColumns);

    const title = worksheet.getCell(1, 1);
    title.value = 'MEGAPLAX S.R.L.';
    title.font = { name: 'Arial', size: 18, bold: true };
    title.alignment = { horizontal: 'center', vertical: 'middle' };

    worksheet.getRow(1).height = 30;

    worksheet.mergeCells(2, 1, 2, totalColumns);

    const subtitle = worksheet.getCell(2, 1);
    subtitle.value = 'PRODUCCIÓN POR HORA EN CORTADORA';
    subtitle.font = { name: 'Arial', size: 13, bold: true };
    subtitle.alignment = { horizontal: 'center', vertical: 'middle' };

    worksheet.getRow(2).height = 25;

    // ==========================
    // RECORD INFORMATION
    // ==========================

    worksheet.getCell('A4').value = 'Fecha:';
    worksheet.getCell('B4').value = record.date;
    worksheet.getCell('B4').numFmt = 'dd/mm/yyyy';

    worksheet.getCell('C4').value = 'Turno:';
    worksheet.getCell('D4').value = record.shift;

    worksheet.getCell('E4').value = 'Anotador:';

    worksheet.mergeCells(4, 6, 4, totalColumns);
    worksheet.getCell('F4').value = record.annotator;

    ['A4', 'C4', 'E4'].forEach((address) => {
      worksheet.getCell(address).font = { bold: true };
    });

    // ==========================
    // PRODUCTION TABLE
    // ==========================

    const headers = [
      'Cortadora',
      'Producto',
      ...Array.from({ length: hoursCount }, (_, i) => `Hora ${i + 1}`),
      'Promedio',
    ];

    const headerRow = worksheet.addRow(headers);

    headerRow.height = 30;

    headerRow.eachCell((cell) => {
      cell.font = {
        bold: true,
        color: { argb: 'FFFFFFFF' },
        size: 10,
      };

      cell.fill = {
        type: 'pattern',
        pattern: 'solid',
        fgColor: { argb: 'FFE5484D' },
      };

      cell.alignment = {
        horizontal: 'center',
        vertical: 'middle',
        wrapText: true,
      };

      cell.border = {
        top: { style: 'thin' },
        bottom: { style: 'thin' },
        left: { style: 'thin' },
        right: { style: 'thin' },
      };
    });

    // ==========================
    // CUTTER DATA
    // ==========================

    for (const cutter of record.cutters) {
      for (const line of cutter.lines) {
        const weights = line.measurements
          .slice(0, hoursCount)
          .map((m) => m.weight)
          .filter((weight): weight is number => weight !== null);

        // Average of the recorded weights.
        const average =
          weights.length > 0
            ? weights.reduce((total, weight) => total + weight, 0) / weights.length
            : null;

        // Each hour shows the weight and the identifier below it.
        const measurements = Array.from({ length: hoursCount }, (_, i) => {
          const measurement = line.measurements[i];

          if (!measurement) return '';

          const weight =
            measurement.weight !== null ? measurement.weight.toFixed(2) : '';

          const identifier = measurement.identifier || '';

          return `${weight}\n${identifier}`;
        });

        const row = worksheet.addRow([
          cutter.name,
          line.code,
          ...measurements,
          average,
        ]);

        row.height = 38;

        row.eachCell((cell, columnNumber) => {
          cell.alignment = {
            horizontal: 'center',
            vertical: 'middle',
            wrapText: true,
          };

          cell.border = {
            top: { style: 'thin' },
            bottom: { style: 'thin' },
            left: { style: 'thin' },
            right: { style: 'thin' },
          };

          if (columnNumber === totalColumns) {
            cell.font = { bold: true };
            cell.numFmt = '0.00';
          }
        });
      }
    }

    // ==========================
    // SIGNATURES
    // ==========================

    const signatureRow = worksheet.rowCount + 3;
    const middle = Math.floor(totalColumns / 2);

    worksheet.mergeCells(signatureRow, 1, signatureRow, middle);
    worksheet.getCell(signatureRow, 1).value =
      'Entregado por: __________________________';

    worksheet.mergeCells(signatureRow, middle + 1, signatureRow, totalColumns);
    worksheet.getCell(signatureRow, middle + 1).value =
      'Recibido por: __________________________';

    worksheet.getCell(signatureRow, 1).alignment = { vertical: 'middle' };
    worksheet.getCell(signatureRow, middle + 1).alignment = { vertical: 'middle' };

    worksheet.getRow(signatureRow).height = 35;

    // ==========================
    // DOWNLOAD EXCEL
    // ==========================

    const buffer = await workbook.xlsx.writeBuffer();

    const blob = new Blob([buffer], {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    });

    const url = URL.createObjectURL(blob);

    const link = document.createElement('a');
    link.href = url;
    link.download = this.buildFileName(record);
    link.click();

    URL.revokeObjectURL(url);
  }

  private buildFileName(record: WeightRecord): string {
    const date = new Date(record.date);

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `Produccion_${record.shift}_${year}-${month}-${day}.xlsx`;
  }
}