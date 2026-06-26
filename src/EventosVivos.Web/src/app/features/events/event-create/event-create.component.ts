import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { EventService } from '@services/event.service';
import { VenueService } from '@services/venue.service';
import { Venue } from '@models/index';
import { extractError } from '@services/error-utils';

@Component({
  selector: 'app-event-create',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './event-create.component.html'
})
export class EventCreateComponent implements OnInit {
  title = '';
  description = '';
  venueId = 0;
  capacity = 0;
  startDate = '';
  endDate = '';
  price = 0;
  type = 'conferencia';
  venues: Venue[] = [];
  error = '';
  submitting = false;
  success = false;

  constructor(
    private readonly eventService: EventService,
    private readonly venueService: VenueService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    this.venueService.getAll().subscribe(v => this.venues = v);
  }

  submit(): void {
    if (this.submitting) return;
    this.submitting = true;
    this.error = '';

    this.eventService.create({
      title: this.title,
      description: this.description,
      venueId: this.venueId,
      capacity: this.capacity,
      startDate: new Date(this.startDate).toISOString(),
      endDate: new Date(this.endDate).toISOString(),
      price: this.price,
      type: this.type
    }).subscribe({
      next: () => {
        this.success = true;
        this.submitting = false;
      },
      error: (err) => {
        this.error = extractError(err, 'Error al crear evento');
        this.submitting = false;
      }
    });
  }
}
