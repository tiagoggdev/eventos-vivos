import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ReservationService } from '@services/reservation.service';
import { ReservationResponse } from '@models/index';
import { extractError } from '@services/error-utils';

@Component({
  selector: 'app-reservation-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reservation-admin.component.html'
})
export class ReservationAdminComponent {
  reservationId = 0;
  result?: ReservationResponse;
  error = '';
  loading = false;

  constructor(private readonly reservationService: ReservationService) {}

  pay(): void {
    if (!this.reservationId) return;
    this.loading = true;
    this.error = '';
    this.result = undefined;

    this.reservationService.pay(this.reservationId).subscribe({
      next: (r) => {
        this.result = r;
        this.loading = false;
      },
      error: (err) => {
        this.error = extractError(err, 'Error al confirmar pago');
        this.loading = false;
      }
    });
  }

  cancel(): void {
    if (!this.reservationId) return;
    this.loading = true;
    this.error = '';
    this.result = undefined;

    this.reservationService.cancelAdmin(this.reservationId).subscribe({
      next: (r) => {
        this.result = r;
        this.loading = false;
      },
      error: (err) => {
        this.error = extractError(err, 'Error al cancelar reserva');
        this.loading = false;
      }
    });
  }

  getStatusVariant(status: string): string {
    const variants: Record<string, string> = {
      confirmada: 'badge-success',
      pendiente_pago: 'badge-warning',
      cancelada: 'badge-danger'
    };
    return variants[status] || 'badge-neutral';
  }
}
