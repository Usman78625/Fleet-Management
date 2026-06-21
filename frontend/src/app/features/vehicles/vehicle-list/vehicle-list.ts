import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { VehicleService } from '../../../core/services/vehicle.service';
import { PagedResult, Vehicle, VehicleQuery } from '../../../core/models/vehicle.model';
import { VehicleForm } from '../vehicle-form/vehicle-form';

interface Column {
  key: string;
  label: string;
  sortable: boolean;
  align?: 'right';
}

const PAGE_SIZES = [6, 12, 24];

@Component({
  selector: 'app-vehicle-list',
  imports: [ReactiveFormsModule, VehicleForm, CurrencyPipe, DecimalPipe],
  templateUrl: './vehicle-list.html',
  styleUrl: './vehicle-list.scss'
})
export class VehicleList implements OnInit {
  private readonly vehicleService = inject(VehicleService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly columns: Column[] = [
    { key: 'make', label: 'Make', sortable: true },
    { key: 'model', label: 'Model', sortable: true },
    { key: 'year', label: 'Year', sortable: true },
    { key: 'vehicleType', label: 'Type', sortable: true },
    { key: 'color', label: 'Color', sortable: true },
    { key: 'vin', label: 'VIN', sortable: true },
    { key: 'mileage', label: 'Mileage', sortable: true, align: 'right' },
    { key: 'fuelType', label: 'Fuel', sortable: true },
    { key: 'status', label: 'Status', sortable: true },
    { key: 'price', label: 'Price', sortable: true, align: 'right' }
  ];

  protected readonly pageSizes = PAGE_SIZES;
  protected readonly searchControl = new FormControl('', { nonNullable: true });

  protected readonly result = signal<PagedResult<Vehicle>>({
    items: [], page: 1, pageSize: 6, totalItems: 0, totalPages: 0
  });
  protected readonly loading = signal(false);
  protected readonly loadError = signal<string | null>(null);

  // Query state
  private readonly sortBy = signal('createdAt');
  protected readonly sortDir = signal<'asc' | 'desc'>('desc');
  protected readonly currentSort = this.sortBy.asReadonly();
  protected readonly page = signal(1);
  protected readonly pageSize = signal(6);

  // Modal / dialog state
  protected readonly showForm = signal(false);
  protected readonly editing = signal<Vehicle | null>(null);
  protected readonly pendingDelete = signal<Vehicle | null>(null);
  protected readonly deleting = signal(false);

  protected readonly rangeStart = computed(() =>
    this.result().totalItems === 0 ? 0 : (this.result().page - 1) * this.result().pageSize + 1);
  protected readonly rangeEnd = computed(() =>
    Math.min(this.result().page * this.result().pageSize, this.result().totalItems));

  ngOnInit(): void {
    this.searchControl.valueChanges
      .pipe(debounceTime(300), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe(() => {
        this.page.set(1);
        this.load();
      });
    this.load();
  }

  private buildQuery(): VehicleQuery {
    return {
      search: this.searchControl.value,
      sortBy: this.sortBy(),
      sortDir: this.sortDir(),
      page: this.page(),
      pageSize: this.pageSize()
    };
  }

  protected load(): void {
    this.loading.set(true);
    this.loadError.set(null);
    this.vehicleService.getVehicles(this.buildQuery()).subscribe({
      next: (res) => {
        this.result.set(res);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        // 401s are handled globally by the interceptor (redirect to login);
        // surface everything else so the user isn't left staring at a blank table.
        if (err?.status !== 401) {
          this.loadError.set('Could not load vehicles. Check your connection and try again.');
        }
      }
    });
  }

  protected sort(column: Column): void {
    if (!column.sortable) return;
    if (this.sortBy() === column.key) {
      this.sortDir.set(this.sortDir() === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortBy.set(column.key);
      this.sortDir.set('asc');
    }
    this.load();
  }

  protected changePageSize(size: number): void {
    this.pageSize.set(size);
    this.page.set(1);
    this.load();
  }

  protected goToPage(p: number): void {
    if (p < 1 || p > this.result().totalPages || p === this.page()) return;
    this.page.set(p);
    this.load();
  }

  protected get pageNumbers(): number[] {
    const total = this.result().totalPages;
    return Array.from({ length: total }, (_, i) => i + 1);
  }

  // ---- CRUD actions ----
  protected openCreate(): void {
    this.editing.set(null);
    this.showForm.set(true);
  }

  protected openEdit(vehicle: Vehicle): void {
    this.editing.set(vehicle);
    this.showForm.set(true);
  }

  protected onSaved(): void {
    this.showForm.set(false);
    this.editing.set(null);
    this.load();
  }

  protected closeForm(): void {
    this.showForm.set(false);
    this.editing.set(null);
  }

  protected askDelete(vehicle: Vehicle): void {
    this.pendingDelete.set(vehicle);
  }

  protected confirmDelete(): void {
    const vehicle = this.pendingDelete();
    if (!vehicle) return;
    this.deleting.set(true);
    this.vehicleService.delete(vehicle.id).subscribe({
      next: () => {
        this.deleting.set(false);
        this.pendingDelete.set(null);
        // Step back a page if we just removed the last row on it.
        if (this.result().items.length === 1 && this.page() > 1) {
          this.page.set(this.page() - 1);
        }
        this.load();
      },
      error: () => {
        this.deleting.set(false);
        this.pendingDelete.set(null);
      }
    });
  }

  protected cancelDelete(): void {
    this.pendingDelete.set(null);
  }
}
