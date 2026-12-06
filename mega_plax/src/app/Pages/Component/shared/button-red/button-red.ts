import { Component, EventEmitter, Input, Output } from '@angular/core';

export type ButtonVariant = 'primary' | 'secondary' | 'text';
export type ButtonSize = 'sm' | 'md' | 'lg';

@Component({
  selector: 'app-button-red',
  imports: [],
  templateUrl: './button-red.html',
  styleUrl: './button-red.css',
  host: {
    '[class.full-width]': 'fullWidth',
  },
})

export class ButtonRed {
  @Input() variant: ButtonVariant = 'primary';
  @Input() size: ButtonSize = 'md';
  @Input() type: 'button' | 'submit' | 'reset' = 'button';
  @Input() disabled = false;
  @Input() loading = false;
  @Input() fullWidth = false;

  @Output() clicked = new EventEmitter<MouseEvent>();

  get inactive(): boolean {
    return this.disabled || this.loading;
  }

  onClick(event: MouseEvent): void {
    if (this.inactive) {
      event.preventDefault();
      return;
    }
    this.clicked.emit(event);
  }
}