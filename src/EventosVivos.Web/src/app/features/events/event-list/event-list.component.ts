import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { EventService } from '@services/event.service';
import { VenueService } from '@services/venue.service';
import { EventResponse, Venue } from '@models/index';
import { EmptyStateComponent } from '@shared/components/empty-state/empty-state.component';
import { extractError } from '@services/error-utils';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-event-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, EmptyStateComponent],
  templateUrl: './event-list.component.html'
})
export class EventListComponent implements OnInit {
  events: EventResponse[] = [];
  venues: Venue[] = [];
  loading = false;
  error = '';
  search = '';
  filterType = '';
  filterVenue = '';
  filterStatus = '';
  startDateFrom = '';

  constructor(
    private readonly eventService: EventService,
    private readonly venueService: VenueService
  ) {}

  ngOnInit(): void {
    this.venueService.getAll().subscribe(v => this.venues = v);
    this.load();
  }

  private toIso(value: string): string | undefined {
    return value ? new Date(value).toISOString() : undefined;
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.eventService.getAll({
      search: this.search || undefined,
      type: this.filterType || undefined,
      venueId: this.filterVenue ? Number(this.filterVenue) : undefined,
      status: this.filterStatus || undefined,
      startDateFrom: this.toIso(this.startDateFrom)
    }).subscribe({
      next: data => {
        this.events = data;
        this.loading = false;
      },
      error: (err: HttpErrorResponse) => {
        this.error = extractError(err, 'Error al cargar eventos');
        this.loading = false;
      }
    });
  }

  getTypeStyle(type: string): string {
    const styles: Record<string, string> = {
      conferencia: 'bg-primary-500',
      taller: 'bg-amber-500',
      concierto: 'bg-accent-500'
    };
    return styles[type] || 'bg-surface-500';
  }

  getTypeLabel(type: string): string {
    const labels: Record<string, string> = {
      conferencia: 'Conferencia',
      taller: 'Taller',
      concierto: 'Concierto'
    };
    return labels[type] || type;
  }

  getStatusVariant(status: string): string {
    const variants: Record<string, string> = {
      activo: 'badge-success',
      completado: 'badge-info',
      cancelado: 'badge-danger'
    };
    return variants[status] || 'badge-neutral';
  }

  getAvailabilityPercent(event: EventResponse): number {
    if (event.capacity === 0) return 0;
    return Math.round(((event.capacity - event.availableTickets) / event.capacity) * 100);
  }
}
