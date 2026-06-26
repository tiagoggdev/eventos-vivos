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
  selector: 'app-admin-event-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, EmptyStateComponent],
  templateUrl: './admin-event-list.component.html'
})
export class AdminEventListComponent implements OnInit {
  events: EventResponse[] = [];
  venues: Venue[] = [];
  loading = false;
  error = '';
  search = '';
  filterType = '';
  filterVenue = '';
  filterStatus = '';
  showCancelModal = false;
  eventToCancel?: EventResponse;

  constructor(
    private readonly eventService: EventService,
    private readonly venueService: VenueService
  ) {}

  ngOnInit(): void {
    this.venueService.getAll().subscribe(v => this.venues = v);
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.eventService.getAll({
      search: this.search || undefined,
      type: this.filterType || undefined,
      venueId: this.filterVenue ? Number(this.filterVenue) : undefined,
      status: this.filterStatus || undefined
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

  openCancelModal(e: EventResponse): void {
    this.eventToCancel = e;
    this.showCancelModal = true;
  }

  closeCancelModal(): void {
    this.showCancelModal = false;
    this.eventToCancel = undefined;
  }

  confirmCancel(): void {
    if (!this.eventToCancel) return;
    const id = this.eventToCancel.id;
    this.showCancelModal = false;
    this.eventToCancel = undefined;

    this.eventService.cancel(id).subscribe({
      next: () => this.load(),
      error: (err) => this.error = extractError(err, 'Error al cancelar el evento')
    });
  }
}
