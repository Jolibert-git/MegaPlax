export interface Production {
  id: number;
  operatorId: number;
  cuttingMachineId: number;
  productId: number;
  productionDate: string;
  plannedPounds: number;
  actualPounds: number;
}