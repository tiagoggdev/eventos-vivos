import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { EventService } from '@services/event.service';
import { ReservationService } from '@services/reservation.service';
import { EventResponse } from '@models/index';
import { extractError } from '@services/error-utils';

@Component({
  selector: 'app-reservation-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './reservation-form.component.html'
})
export class ReservationFormComponent implements OnInit {
  eventReservation?: EventResponse;
  quantity = 1;
  buyerName = '';
  buyerEmail = '';
  error = '';
  success = false;
  reservationId = 0;
  reservationCode = '';
  submitting = false;
  private eventId = 0;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly eventService: EventService,
    private readonly reservationService: ReservationService
  ) {}

  ngOnInit(): void {
    this.eventId = Number(this.route.snapshot.params['id']);
    this.eventService.getById(this.eventId).subscribe({
      next: e => this.eventReservation = e,
      error: () => this.router.navigate(['/events'])
    });
  }

  get maxTickets(): number {
    if (!this.eventReservation) return 1;
    if (this.eventReservation.price > 100) return 10;
    return this.eventReservation.availableTickets;
  }

  submit(): void {
    if (this.submitting) return;
    this.submitting = true;
    this.error = '';

    this.reservationService.create({
      eventId: this.eventId,
      quantity: this.quantity,
      buyerName: this.buyerName,
      buyerEmail: this.buyerEmail
    }).subscribe({
      next: (r) => {
        this.success = true;
        this.reservationId = r.id;
        this.reservationCode = r.reservationCode || '';
        this.submitting = false;
        this.eventService.getById(this.eventId).subscribe({
          next: e => this.eventReservation = e
        });
      },
      error: (err) => {
        this.error = extractError(err, 'Error al reservar');
        this.submitting = false;
      }
    });
  }
}
