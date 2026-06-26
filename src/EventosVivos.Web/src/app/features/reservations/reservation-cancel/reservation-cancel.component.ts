import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ReservationService } from '@services/reservation.service';
import { extractError } from '@services/error-utils';

@Component({
  selector: 'app-reservation-cancel',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './reservation-cancel.component.html'
})
export class ReservationCancelComponent {
  reservationId = 0;
  error = '';
  success = false;
  submitting = false;

  constructor(private readonly reservationService: ReservationService) {}

  submit(): void {
    if (this.submitting || !this.reservationId) return;
    this.submitting = true;
    this.error = '';
    this.success = false;

    this.reservationService.cancel(this.reservationId).subscribe({
      next: () => {
        this.success = true;
        this.submitting = false;
      },
      error: (err) => {
        this.error = extractError(err, 'Error al cancelar reserva');
        this.submitting = false;
      }
    });
  }
}
