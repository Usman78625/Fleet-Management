export type VehicleType = 'Sedan' | 'SUV' | 'Truck' | 'Coupe' | 'Van';
export type FuelType = 'Petrol' | 'Diesel' | 'Electric' | 'Hybrid';
export type VehicleStatus = 'Available' | 'Sold' | 'Maintenance';

export const VEHICLE_TYPES: VehicleType[] = ['Sedan', 'SUV', 'Truck', 'Coupe', 'Van'];
export const FUEL_TYPES: FuelType[] = ['Petrol', 'Diesel', 'Electric', 'Hybrid'];
export const VEHICLE_STATUSES: VehicleStatus[] = ['Available', 'Sold', 'Maintenance'];

export interface Vehicle {
  id: number;
  make: string;
  model: string;
  year: number;
  vehicleType: VehicleType;
  color: string;
  vin: string;
  mileage: number;
  fuelType: FuelType;
  status: VehicleStatus;
  price: number;
  createdAt: string;
  updatedAt: string;
}

/** Payload shape for create/update — everything except server-managed fields. */
export type VehiclePayload = Omit<Vehicle, 'id' | 'createdAt' | 'updatedAt'>;

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
}

export interface VehicleQuery {
  search: string;
  sortBy: string;
  sortDir: 'asc' | 'desc';
  page: number;
  pageSize: number;
}
