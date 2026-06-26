import { Component, input } from '@angular/core';
import { NgClass } from '@angular/common';

type BadgeVariant = 'primary' | 'success' | 'danger' | 'warning' | 'info' | 'neutral';

@Component({
  selector: 'app-badge',
  standalone: true,
  imports: [NgClass],
  template: `
    <span [ngClass]="'badge-' + variant()" class="inline-flex items-center gap-1">
      <ng-content />
    </span>
  `
})
export class BadgeComponent {
  variant = input<BadgeVariant>('neutral');
}
