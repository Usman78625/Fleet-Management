import { Component, EventEmitter, Input, OnInit, Output, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { VehicleService } from '../../../core/services/vehicle.service';
import {
  FUEL_TYPES, VEHICLE_STATUSES, VEHICLE_TYPES, Vehicle, VehiclePayload
} from '../../../core/models/vehicle.model';

@Component({
  selector: 'app-vehicle-form',
  imports: [ReactiveFormsModule],
  templateUrl: './vehicle-form.html',
  styleUrl: './vehicle-form.scss'
})
export class VehicleForm implements OnInit {
  /** When provided, the form edits this vehicle; otherwise it creates a new one. */
  @Input() vehicle: Vehicle | null = null;
  @Output() saved = new EventEmitter<Vehicle>();
  @Output() cancelled = new EventEmitter<void>();

  private readonly fb = inject(FormBuilder);
  private readonly vehicleService = inject(VehicleService);

  protected readonly vehicleTypes = VEHICLE_TYPES;
  protected readonly fuelTypes = FUEL_TYPES;
  protected readonly statuses = VEHICLE_STATUSES;

  protected readonly submitting = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    make: ['', [Validators.required, Validators.maxLength(60)]],
    model: ['', [Validators.required, Validators.maxLength(60)]],
    year: [new Date().getFullYear(), [Validators.required, Validators.min(1900), Validators.max(2100)]],
    vehicleType: ['Sedan', [Validators.required]],
    color: ['', [Validators.required, Validators.maxLength(40)]],
    vin: ['', [Validators.required, Validators.pattern(/^[A-HJ-NPR-Z0-9]{17}$/i)]],
    mileage: [0, [Validators.required, Validators.min(0)]],
    fuelType: ['Petrol', [Validators.required]],
    status: ['Available', [Validators.required]],
    price: [0, [Validators.required, Validators.min(0)]]
  });

  get isEdit(): boolean { return this.vehicle !== null; }

  /** Keep the VIN field upper-cased as the user types (VINs are canonical uppercase). */
  protected uppercaseVin(event: Event): void {
    const value = (event.target as HTMLInputElement).value.toUpperCase();
    this.form.controls.vin.setValue(value);
  }

  ngOnInit(): void {
    if (this.vehicle) {
      const { id, createdAt, updatedAt, ...rest } = this.vehicle;
      this.form.patchValue(rest);
    }
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.submitting.set(true);
    this.error.set(null);

    const payload = this.form.getRawValue() as unknown as VehiclePayload;
    const request$ = this.vehicle
      ? this.vehicleService.update(this.vehicle.id, payload)
      : this.vehicleService.create(payload);

    request$.subscribe({
      next: (v) => this.saved.emit(v),
      error: (err) => {
        this.error.set(err?.error?.message ?? 'Could not save the vehicle. Please review the fields.');
        this.submitting.set(false);
      }
    });
  }
}
