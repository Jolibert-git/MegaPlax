export type Shift = 'A' | 'B' | 'C' | 'D' | 'E';
export type View = 'history' | 'form';

export interface Measurement {
  weight: number | null;
  identifier: string; // frequency number of the bale
}

export interface Line {
  id: number;
  code: string; // product code
  standard: number | null;
  measurements: Measurement[]; // one per hour (8 or 12 depending on the shift)
  saved: boolean;
  error: string;
}

export interface Cutter {
  id: number;
  name: string;
  lines: Line[]; // more than one if the product changes on the same cutter
}

export interface WeightRecord {
  id: number;
  annotator: string;
  date: Date;
  shift: Shift;
  cutters: Cutter[];
}