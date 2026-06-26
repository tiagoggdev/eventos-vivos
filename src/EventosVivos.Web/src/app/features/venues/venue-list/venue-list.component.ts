import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { VenueService } from '@services/venue.service';
import { Venue } from '@models/index';
import { EmptyStateComponent } from '@shared/components/empty-state/empty-state.component';
import { extractError } from '@services/error-utils';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-venue-list',
  standalone: true,
  imports: [CommonModule, EmptyStateComponent],
  templateUrl: './venue-list.component.html'
})
export class VenueListComponent implements OnInit {
  venues: Venue[] = [];
  loading = false;
  error = '';

  constructor(private readonly venueService: VenueService) {}

  ngOnInit(): void {
    this.loading = true;
    this.venueService.getAll().subscribe({
      next: data => {
        this.venues = data;
        this.loading = false;
      },
      error: (err: HttpErrorResponse) => {
        this.error = extractError(err, 'Error al cargar venues');
        this.loading = false;
      }
    });
  }
}
