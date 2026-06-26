import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'events', pathMatch: 'full' },

  {
    path: '',
    loadComponent: () => import('@core/layouts/public-layout/public-layout.component')
      .then(c => c.PublicLayoutComponent),
    children: [
      {
        path: 'events',
        loadComponent: () => import('@features/events/event-list/event-list.component')
          .then(c => c.EventListComponent)
      },
      {
        path: 'events/:id/reserve',
        loadComponent: () => import('@features/reservations/reservation-form/reservation-form.component')
          .then(c => c.ReservationFormComponent)
      },
      {
        path: 'venues',
        loadComponent: () => import('@features/venues/venue-list/venue-list.component')
          .then(c => c.VenueListComponent)
      },
      {
        path: 'reservations/cancel',
        loadComponent: () => import('@features/reservations/reservation-cancel/reservation-cancel.component')
          .then(c => c.ReservationCancelComponent)
      }
    ]
  },

  {
    path: 'admin',
    loadComponent: () => import('@core/layouts/admin-layout/admin-layout.component')
      .then(c => c.AdminLayoutComponent),
    children: [
      {
        path: 'events',
        loadComponent: () => import('@features/events/admin-event-list/admin-event-list.component')
          .then(c => c.AdminEventListComponent)
      },
      {
        path: 'events/new',
        loadComponent: () => import('@features/events/event-create/event-create.component')
          .then(c => c.EventCreateComponent)
      },
      {
        path: 'events/:id/report',
        loadComponent: () => import('@features/events/event-report/event-report.component')
          .then(c => c.EventReportComponent)
      },
      {
        path: 'reservations',
        loadComponent: () => import('@features/reservations/reservation-admin/reservation-admin.component')
          .then(c => c.ReservationAdminComponent)
      },
      { path: '', redirectTo: 'events', pathMatch: 'full' }
    ]
  }
];
