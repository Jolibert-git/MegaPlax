import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonRed } from '../../../Component/shared/button-red/button-red';
import { Observable, of, delay } from 'rxjs';

import {
  Shift,
  View,
  Line,
  Cutter,
  WeightRecord,
  CuttingMachine,
} from '../../../../models/model-weight';

import { WeightExcelService } from './excel-service/weight-excel.service';

const HOURS = 12;
const DRAFT_KEY = 'megaplax.weight.draft';

@Component({
  selector: 'app-take-weight',
  imports: [ButtonRed, FormsModule, DatePipe],
  templateUrl: './take-weight.html',
  styleUrl: './take-weight.css',
})


export class TakeWeight {
  private readonly excelService = inject(WeightExcelService);

  //private readonly machineService = inject(CuttingMachineService);
  private readonly machineService = {
    getActive: (): Observable<CuttingMachine[]> =>
      of(
        Array.from({ length: 20 }, (_, i) => ({ id: i + 1, code: String(i + 1) })),
      ).pipe(delay(500)),
  };



  // Counter for unique line ids
  private counter = Date.now();

  readonly shifts: Shift[] = ['D', 'E'];
  readonly hours = Array.from({ length: HOURS }, (_, i) => i + 1);
  readonly currentAnnotator = 'Anotador Demo'; // will come from the logged-in user later

  readonly view = signal<View>('history');

  // ---------- History ----------
  readonly history = signal<WeightRecord[]>([
    this.sampleRecord(1, 'Juan Pérez', 3, 'E'),
    this.sampleRecord(2, 'María Gómez', 2, 'D'),
    this.sampleRecord(3, 'Carlos Díaz', 1, 'E'),
    this.sampleRecord(4, 'Juan Pérez', 0, 'D'),
  ]);

  // Most recent first
  readonly sortedHistory = computed(() =>
    [...this.history()].sort(
      (a, b) => b.date.getTime() - a.date.getTime() || b.id - a.id,
    ),
  );

  // ---------- Form ----------
  readonly editingId = signal<number | null>(null);
  readonly shift = signal<Shift>('D');
  readonly formAnnotator = signal(this.currentAnnotator);
  readonly formDate = signal(new Date());
  readonly cutters = signal<Cutter[]>([]);
  readonly generalMessage = signal('');
  readonly loading = signal(false);
  readonly loadError = signal('');

  private activeMachines: CuttingMachine[] = [];
  private pendingExisting: Cutter[] = []; // data to merge with the active machines

  // ========== History ==========
  add(): void {
    const draft = this.readDraft();
    this.editingId.set(null);
    this.formAnnotator.set(this.currentAnnotator);
    this.formDate.set(new Date());
    this.shift.set(draft?.shift ?? 'D');
    this.openForm(draft?.cutters ?? []);
  }

  editRecord(record: WeightRecord): void {
    this.editingId.set(record.id);
    this.formAnnotator.set(record.annotator);
    this.formDate.set(record.date);
    this.shift.set(record.shift);
    this.openForm(structuredClone(record.cutters));
  }

  deleteRecord(record: WeightRecord): void {
    if (!confirm('¿Eliminar este registro de pesos?')) return;
    this.history.update((h) => h.filter((r) => r.id !== record.id));
    // Backend call would go here
  }

  async printRecord(record: WeightRecord): Promise<void> {
    try {
      await this.excelService.exportToExcel(record);
    } catch (error) {
      console.error('Error generating the Excel file:', error);
      alert('No fue posible generar el documento Excel.');
    }
  }

  goBack(): void {
    this.view.set('history');
    this.editingId.set(null);
    this.generalMessage.set('');
  }

  // ========== Loading the cutters ==========
  private openForm(existing: Cutter[]): void {
    this.pendingExisting = existing;
    this.generalMessage.set('');
    this.view.set('form');
    this.loadMachines();
  }

  retryLoad(): void {
    this.loadMachines();
  }

  private loadMachines(): void {
    this.loading.set(true);
    this.loadError.set('');

    this.machineService.getActive().subscribe({
      next: (machines) => {
        this.activeMachines = machines;
        this.cutters.set(this.buildForm(machines, this.pendingExisting));
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.loadError.set('No se pudo cargar la lista de cortadoras.');
      },
    });
  }

  // One entry per active machine; existing data (draft or record) takes priority
  private buildForm(machines: CuttingMachine[], existing: Cutter[]): Cutter[] {
    const byId = new Map(existing.map((c) => [c.id, c]));
    const merged = machines.map((m) => byId.get(m.id) ?? this.createCutter(m));
    // Cutters that have data but are no longer active are kept
    const extras = existing.filter((c) => !machines.some((m) => m.id === c.id));
    return [...merged, ...extras].sort((a, b) => a.id - b.id);
  }

  // ========== Per cutter ==========
  setIdle(cutter: Cutter, idle: boolean): void {
    if (idle && !this.isCutterEmpty(cutter)) {
      if (!confirm(`Se descartarán los datos de la cortadora ${cutter.code}. ¿Continuar?`)) return;
    }
    cutter.idle = idle;
    cutter.saved = false;
    cutter.error = '';
    cutter.lines = [this.createLine()];
    this.refresh();
    this.persistDraft();
  }

  addProductChange(cutter: Cutter): void {
    cutter.lines.push(this.createLine());
    cutter.error = '';
    this.refresh();
  }

  removeLine(cutter: Cutter, line: Line): void {
    cutter.lines = cutter.lines.filter((l) => l.id !== line.id);
    this.refresh();
  }

  saveCutter(cutter: Cutter): void {
    cutter.error = this.validate(cutter);
    if (!cutter.error) {
      cutter.saved = true; // locks every line of this cutter
      this.persistDraft(); // backend call would go here
    }
    this.refresh();
  }

  editCutter(cutter: Cutter): void {
    cutter.saved = false;
    cutter.error = '';
    this.refresh();
  }

  clearCutter(cutter: Cutter): void {
    if (!confirm(`¿Eliminar los datos de la cortadora ${cutter.code}?`)) return;
    cutter.lines = [this.createLine()];
    cutter.saved = false;
    cutter.error = '';
    this.refresh();
    this.persistDraft(); // backend call would go here
  }

  // ========== Bottom section ==========
  saveAll(): void {
    const pending = this.cutters().filter(
      (c) => !c.idle && !c.saved && !this.isCutterEmpty(c),
    );

    let hasErrors = false;
    for (const c of pending) {
      c.error = this.validate(c);
      if (c.error) hasErrors = true;
      else c.saved = true;
    }
    this.refresh();

    if (hasErrors) {
      this.generalMessage.set('Hay cortadoras con datos incompletos. Revísalas antes de guardar.');
      return;
    }

    // Cutters left empty are omitted; "sin producción" cutters are kept
    const included = this.cutters().filter((c) => c.idle || !this.isCutterEmpty(c));

    if (!included.some((c) => !c.idle)) {
      this.generalMessage.set('No hay pesos para guardar.');
      return;
    }

    const data = structuredClone(included);
    const id = this.editingId();

    if (id !== null) {
      this.history.update((h) =>
        h.map((r) => (r.id === id ? { ...r, shift: this.shift(), cutters: data } : r)),
      );
    } else {
      const record: WeightRecord = {
        id: ++this.counter,
        annotator: this.formAnnotator(),
        date: this.formDate(),
        shift: this.shift(),
        cutters: data,
      };
      this.history.update((h) => [record, ...h]);
    }
    // Backend call would go here

    this.clearDraft();
    this.goBack();
  }

  clearAll(): void {
    if (!confirm('¿Limpiar todo el formulario? Se perderán los datos no enviados.')) return;
    this.pendingExisting = [];
    this.cutters.set(this.buildForm(this.activeMachines, []));
    this.clearDraft();
    this.generalMessage.set('');
  }

  onShiftChange(shift: Shift): void {
    this.shift.set(shift);
    this.persistDraft();
  }

  // ========== Utilities ==========
  private validate(cutter: Cutter): string {
    const many = cutter.lines.length > 1;

    for (let n = 0; n < cutter.lines.length; n++) {
      const line = cutter.lines[n];
      const prefix = many ? `Producto ${n + 1}: ` : '';

      if (!line.code.trim()) return `${prefix}indica el código del producto.`;
      if (line.standard === null || line.standard <= 0) return `${prefix}indica el estándar.`;

      let withWeight = 0;
      for (let i = 0; i < line.measurements.length; i++) {
        const m = line.measurements[i];
        const hasWeight = m.weight !== null;
        const hasIdentifier = m.identifier.trim() !== '';
        if (hasWeight && !hasIdentifier) return `${prefix}falta el identificador en la hora ${i + 1}.`;
        if (!hasWeight && hasIdentifier) return `${prefix}falta el peso en la hora ${i + 1}.`;
        if (hasWeight) withWeight++;
      }
      if (withWeight === 0) return `${prefix}ingresa al menos un peso.`;
    }
    return '';
  }

  private isLineEmpty(line: Line): boolean {
    return (
      !line.code.trim() &&
      line.standard === null &&
      line.measurements.every((m) => m.weight === null && !m.identifier.trim())
    );
  }

  private isCutterEmpty(cutter: Cutter): boolean {
    return cutter.lines.every((l) => this.isLineEmpty(l));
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
      measurements: Array.from({ length: HOURS }, () => ({ weight: null, identifier: '' })),
    };
  }

  private createCutter(machine: CuttingMachine): Cutter {
    return {
      id: machine.id,
      code: machine.code,
      idle: false,
      saved: false,
      error: '',
      lines: [this.createLine()],
    };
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

  private readDraft(): { shift: Shift; cutters: Cutter[] } | null {
    try {
      const raw = localStorage.getItem(DRAFT_KEY);
      if (!raw) return null;
      const data = JSON.parse(raw);
      if (Array.isArray(data.cutters) && data.cutters.length) {
        const shift: Shift = data.shift === 'E' ? 'E' : 'D';
        return { shift, cutters: data.cutters as Cutter[] };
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
  private sampleRecord(id: number, annotator: string, daysAgo: number, shift: Shift): WeightRecord {
    const date = new Date();
    date.setDate(date.getDate() - daysAgo);

    const line = this.createLine();
    line.code = 'PRD-001';
    line.standard = 25;
    line.measurements = [24.5, 24.8, 25.1, 24.9, 25.0, 24.7, 25.2, 24.6, 24.9, 25.0, 24.8, 25.1].map(
      (weight, i) => ({ weight, identifier: String(i + 1) }),
    );

    const working: Cutter = {
      id: 1, code: '1', idle: false, saved: true, error: '', lines: [line],
    };
    const idle: Cutter = {
      id: 2, code: '2', idle: true, saved: false, error: '', lines: [this.createLine()],
    };

    return { id, annotator, date, shift, cutters: [working, idle] };
  }
}