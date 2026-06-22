import { DatePipe, isPlatformBrowser } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, PLATFORM_ID, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { EMPTY, Subject, catchError, finalize, interval, merge, startWith, switchMap } from 'rxjs';

import { Vehicle, VehicleStatus } from './models/vehicle.model';
import { VehicleService } from './services/vehicle.service';

@Component({
  selector: 'app-root',
  imports: [DatePipe],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  private readonly vehicleService = inject(VehicleService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly platformId = inject(PLATFORM_ID);
  private readonly refreshRequest = new Subject<void>();

  protected readonly vehicles = signal<Vehicle[]>([]);
  protected readonly isLoading = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly lastUpdated = signal<Date | null>(null);

  constructor() {
    if (isPlatformBrowser(this.platformId)) {
      this.initializeVehicleFeed();
    }
  }

  protected refresh(): void {
    this.refreshRequest.next();
  }

  protected statusClass(status: VehicleStatus): string {
    const classes: Record<VehicleStatus, string> = {
      'En movimiento': 'status--moving',
      Detenido: 'status--stopped',
      'Sin señal': 'status--offline',
    };

    return classes[status];
  }

  private initializeVehicleFeed(): void {
    merge(this.refreshRequest, interval(30_000))
      .pipe(
        startWith(undefined),
        switchMap(() => {
          this.isLoading.set(true);
          this.errorMessage.set(null);

          return this.vehicleService.getVehicles().pipe(
            catchError((error: HttpErrorResponse) => {
              this.errorMessage.set(
                error.status === 0
                  ? 'No fue posible conectar con el servicio de telemetría.'
                  : 'No fue posible cargar los vehículos. Intenta nuevamente.',
              );
              return EMPTY;
            }),
            finalize(() => this.isLoading.set(false)),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((vehicles) => {
        this.vehicles.set(vehicles);
        this.lastUpdated.set(new Date());
      });
  }
}
