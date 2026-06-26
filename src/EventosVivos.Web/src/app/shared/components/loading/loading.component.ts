import { Component, input } from '@angular/core';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-loading',
  standalone: true,
  imports: [NgIf],
  template: `
    <div class="space-y-4 animate-fade-in">
      <ng-container *ngIf="type() === 'card'">
        <div class="card p-6">
          <div class="skeleton h-5 w-3/4 mb-3"></div>
          <div class="skeleton h-4 w-1/2 mb-2"></div>
          <div class="skeleton h-4 w-2/3 mb-4"></div>
          <div class="skeleton h-8 w-24"></div>
        </div>
      </ng-container>

      <ng-container *ngIf="type() === 'text'">
        <div class="flex items-center gap-3 text-surface-400">
          <svg class="animate-spin h-5 w-5" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
            <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
            <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
          </svg>
          <span class="text-sm font-medium">{{ text() }}</span>
        </div>
      </ng-container>

      <ng-container *ngIf="type() === 'skeleton'">
        <div class="skeleton h-4 w-full mb-2"></div>
        <div class="skeleton h-4 w-5/6 mb-2"></div>
        <div class="skeleton h-4 w-4/6"></div>
      </ng-container>
    </div>
  `
})
export class LoadingComponent {
  type = input<'card' | 'text' | 'skeleton'>('text');
  text = input('Cargando...');
}
