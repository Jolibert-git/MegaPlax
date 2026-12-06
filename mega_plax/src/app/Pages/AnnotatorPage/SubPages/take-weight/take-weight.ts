import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonRed } from '../../../Component/shared/button-red/button-red';

import {
  Shift,
  View,
  Line,
  Cutter,
  WeightRecord,
} from '../../../../models/model-weight';

import { WeightExcelService } from './excel-service/weight-excel.service';

const DRAFT_KEY = 'megaplax.weight.draft';

@Component({
  selector: 'app-take-weight',
  imports: [ButtonRed, FormsModule, DatePipe],
  templateUrl: './take-weight.html',
  styleUrl: './take-weight.css',
})


export class TakeWeight {
  private readonly weightExcelService = inject(WeightExcelService);

  // Counter for unique ids (must be declared before the sample data)
  private counter = Date.now();

  readonly shifts: Shift[] = ['A', 'B', 'C', 'D', 'E'];

  readonly hoursByShift: Record<Shift, number> = {
    A: 8,
    B: 8,
    C: 8,
    D: 12,
    E: 12,
  };

  readonly shift = signal<Shift>('A');

  readonly hoursCount = computed(() => this.hoursByShift[this.shift()]);

  readonly hours = computed(() =>
    Array.from({ length: this.hoursCount() }, (_, i) => i + 1),
  );

  readonly currentAnnotator = 'Anotador Demo'; // will come from the logged-in user later

  readonly view = signal<View>('history');

  // ---------- History ----------
  readonly history = signal<WeightRecord[]>([
    this.sampleRecord(1, 'Juan Pérez', 3, 'C'),
    this.sampleRecord(2, 'María Gómez', 2, 'A'),
    this.sampleRecord(3, 'Carlos Díaz', 1, 'B'),
    this.sampleRecord(4, 'Juan Pérez', 0, 'A'),
  ]);

  // Most recent first
  readonly sortedHistory = computed(() =>
    [...this.history()].sort(
      (a, b) => b.date.getTime() - a.date.getTime() || b.id - a.id,
    ),
  );

  // ---------- Form ----------
  readonly editingId = signal<number | null>(null);
  readonly formAnnotator = signal(this.currentAnnotator);
  readonly formDate = signal(new Date());
  readonly cutters = signal<Cutter[]>([]);
  readonly generalMessage = signal('');

  // ========== History ==========
  add(): void {
    this.editingId.set(null);
    this.shift.set('A');
    this.formAnnotator.set(this.currentAnnotator);
    this.formDate.set(new Date());
    this.cutters.set(this.readDraft() ?? this.createForm());
    this.generalMessage.set('');
    this.view.set('form');
  }

  editRecord(record: WeightRecord): void {
    this.editingId.set(record.id);
    this.shift.set(record.shift);
    this.formAnnotator.set(record.annotator);
    this.formDate.set(record.date);
    const copy = structuredClone(record.cutters);
    this.cutters.set(copy.length ? copy : this.createForm());
    this.generalMessage.set('');
    this.view.set('form');
  }

  deleteRecord(record: WeightRecord): void {
    if (!confirm('¿Eliminar este registro de pesos?')) return;
    this.history.update((h) => h.filter((r) => r.id !== record.id));
    // Backend call would go here
  }

  goBack(): void {
    this.view.set('history');
    this.editingId.set(null);
    this.generalMessage.set('');
  }

  // ========== Form rows ==========
  addCutter(): void {
    this.cutters.update((c) => [...c, this.createCutter()]);
  }

  addProductChange(cutter: Cutter): void {
    cutter.lines.push(this.createLine());
    this.refresh();
  }

  saveLine(cutter: Cutter, line: Line): void {
    line.error = this.validate(cutter, line);
    if (!line.error) {
      line.saved = true; // locks the row
      this.persistDraft(); // backend call would go here
    }
    this.refresh();
  }

  editLine(line: Line): void {
    line.saved = false;
    line.error = '';
    this.refresh();
  }

  deleteLine(cutter: Cutter, line: Line): void {
    if (!confirm('¿Eliminar esta fila?')) return;
    cutter.lines = cutter.lines.filter((l) => l.id !== line.id);

    let remaining = this.cutters();
    if (cutter.lines.length === 0) {
      remaining = remaining.filter((c) => c.id !== cutter.id);
    }

    this.cutters.set(remaining.length ? [...remaining] : this.createForm());
    this.persistDraft();
  }

  // ========== Bottom section ==========
  saveAll(): void {
    let hasErrors = false;

    for (const c of this.cutters()) {
      for (const l of c.lines) {
        if (l.saved || this.isLineEmpty(l)) continue;
        l.error = this.validate(c, l);
        if (l.error) hasErrors = true;
        else l.saved = true;
      }
    }
    
    this.refresh();

    if (hasErrors) {
      this.generalMessage.set('Hay filas con datos incompletos. Revísalas antes de guardar.');
      return;
    }

    const cutters = this.cutters()
      .map((c) => ({ ...c, lines: c.lines.filter((l) => !this.isLineEmpty(l)) }))
      .filter((c) => c.lines.length > 0);

    if (cutters.length === 0) {
      this.generalMessage.set('No hay pesos para guardar.');
      return;
    }

    const data = structuredClone(cutters);
    const id = this.editingId();

    if (id !== null) {
      this.history.update((h) =>
        h.map((r) => (r.id === id ? { ...r, shift: this.shift(), cutters: data } : r)),
      );
    } else {
      const newRecord: WeightRecord = {
        id: ++this.counter,
        annotator: this.formAnnotator(),
        date: this.formDate(),
        shift: this.shift(),
        cutters: data,
      };
      this.history.update((h) => [newRecord, ...h]);
    }
    // Backend call would go here

    this.clearDraft();
    this.goBack();
  }

  clearAll(): void {
    if (!confirm('¿Limpiar todo el formulario? Se perderán los datos no enviados.')) return;
    this.cutters.set(this.createForm());
    this.clearDraft();
    this.generalMessage.set('');
  }

  changeShift(newShift: Shift): void {
    this.shift.set(newShift);

    const count = this.hoursCount();

    // Adjust the measurements of every line to the new number of hours
    this.cutters.update((cutters) =>
      cutters.map((c) => ({
        ...c,
        lines: c.lines.map((l) => ({
          ...l,
          measurements: Array.from(
            { length: count },
            (_, i) => l.measurements[i] ?? { weight: null, identifier: '' },
          ),
        })),
      })),
    );

    this.persistDraft();
  }

  async printRecord(record: WeightRecord): Promise<void> {
    try {
      await this.weightExcelService.exportToExcel(record);
    } catch (error) {
      console.error('Error generating the Excel file:', error);
      alert('No fue posible generar el documento Excel.');
    }
  }

  // ========== Utilities ==========
  private validate(cutter: Cutter, line: Line): string {
    if (!cutter.name.trim()) return 'Indica la cortadora.';
    if (!line.code.trim()) return 'Indica el código del producto.';
    if (line.standard === null || line.standard <= 0) return 'Indica el estándar.';

    let withWeight = 0;
    for (let i = 0; i < line.measurements.length; i++) {
      const m = line.measurements[i];
      const hasWeight = m.weight !== null;
      const hasIdentifier = m.identifier.trim() !== '';
      if (hasWeight && !hasIdentifier) return `Falta el identificador en la hora ${i + 1}.`;
      if (!hasWeight && hasIdentifier) return `Falta el peso en la hora ${i + 1}.`;
      if (hasWeight) withWeight++;
    }
    return withWeight === 0 ? 'Ingresa al menos un peso.' : '';
  }

  private isLineEmpty(line: Line): boolean {
    return (
      !line.code.trim() &&
      line.standard === null &&
      line.measurements.every((m) => m.weight === null && !m.identifier.trim())
    );
  }

  // Objects are mutated in place (ngModel); this notifies the signal of the change
  private refresh(): void {
    this.cutters.update((c) => [...c]);
  }

  private createLine(): Line {
    return {
      id: ++this.counter,
      code: '',
      standard: null,
      measurements: this.hours().map(() => ({
        weight: null,
        identifier: '',
      })),
      saved: false,
      error: '',
    };
  }

  private createCutter(): Cutter {
    return { id: ++this.counter, name: '', lines: [this.createLine()] };
  }

  private createForm(): Cutter[] {
    return [this.createCutter(), this.createCutter(), this.createCutter()];
  }

  // ---- Browser draft ----
  private persistDraft(): void {
    if (this.editingId() !== null) return;
    try {
      localStorage.setItem(
        DRAFT_KEY,
        JSON.stringify({ shift: this.shift(), cutters: this.cutters() }),
      );
    } catch {
      /* storage not available */
    }
  }

  private readDraft(): Cutter[] | null {
    try {
      const raw = localStorage.getItem(DRAFT_KEY);
      if (!raw) return null;
      const data = JSON.parse(raw);
      if (Array.isArray(data.cutters) && data.cutters.length) {
        this.shift.set(data.shift ?? 'A');
        return data.cutters as Cutter[];
      }
    } catch {
      /* corrupted draft: ignored */
    }
    return null;
  }

  private clearDraft(): void {
    try {
      localStorage.removeItem(DRAFT_KEY);
    } catch {
      /* nothing */
    }
  }

  // ---- Sample history data ----
  private sampleRecord(
    id: number,
    annotator: string,
    daysAgo: number,
    shift: Shift,
  ): WeightRecord {
    const date = new Date();
    date.setDate(date.getDate() - daysAgo);

    const weights = [24.5, 24.8, 25.1, 24.9, 25.0, 24.7, 25.2, 24.6];
    const line = this.createLine();
    line.code = 'PRD-001';
    line.standard = 25;
    line.saved = true;
    line.measurements = weights.map((weight, i) => ({
      weight,
      identifier: String(i + 1),
    }));

    return {
      id,
      annotator,
      date,
      shift,
      cutters: [{ id: ++this.counter, name: 'Cortadora 1', lines: [line] }],
    };
  }
}