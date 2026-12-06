import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonRed } from '../Component/shared/button-red/button-red';

import { MenuOption } from '../../models/menu-option';



@Component({
  selector: 'app-annotator-page',
  imports: [ButtonRed],
  templateUrl: './annotator-page.app.html',
  styleUrl: './annotator-page.app.css',
})

export class AnnotatorPageApp {

  private readonly router = inject(Router);

  readonly options: MenuOption[] = [
    { label: 'Tomar Producción', route: '/annotator/production' },
    { label: 'Tomar Peso', route: '/annotator/weight' },
    { label: 'Tomar Desperdicio', route: '/annotator/waste' },
    { label: 'Tomar Estándar', route: '/annotator/standard' },
  ];

  open(option: MenuOption): void {
    this.router.navigate([option.route]);
  }
  
}