import { Component, input } from '@angular/core';
import { NgClass } from '@angular/common';

@Component({
  selector: 'app-card',
  standalone: true,
  imports: [NgClass],
  template: `
    <div [ngClass]="[
      'card',
      hoverable() ? 'card-hover cursor-pointer' : ''
    ]">
      <ng-content />
    </div>
  `
})
export class CardComponent {
  hoverable = input(false);
}
