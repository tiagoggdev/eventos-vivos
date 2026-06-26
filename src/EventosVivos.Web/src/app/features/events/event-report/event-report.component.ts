import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { EventService } from '@services/event.service';
import { OccupancyReport } from '@models/index';
import { extractError } from '@services/error-utils';

@Component({
  selector: 'app-event-report',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './event-report.component.html'
})
export class EventReportComponent implements OnInit {
  report?: OccupancyReport;
  loading = false;
  error = '';

  constructor(
    private readonly route: ActivatedRoute,
    private readonly eventService: EventService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.params['id']);
    this.loading = true;
    this.eventService.getReport(id).subscribe({
      next: (r) => {
        this.report = r;
        this.loading = false;
      },
      error: (err) => {
        this.error = extractError(err, 'Error al cargar reporte');
        this.loading = false;
      }
    });
  }

  getStatusVariant(status: string): string {
    const variants: Record<string, string> = {
      activo: 'badge-success',
      completado: 'badge-info',
      cancelado: 'badge-danger'
    };
    return variants[status] || 'badge-neutral';
  }
}
