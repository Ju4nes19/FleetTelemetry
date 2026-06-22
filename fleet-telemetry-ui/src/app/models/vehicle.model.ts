export type VehicleStatus = 'En movimiento' | 'Detenido' | 'Sin señal';

export interface Vehicle {
  readonly vehicleId: string;
  readonly lat: number;
  readonly lng: number;
  readonly lastSeen: string;
  readonly status: VehicleStatus;
}
