import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { ButtonRed } from '../Component/shared/button-red/button-red';

import { MenuOption } from '../../models/menu-option';


@Component({
  selector: 'app-data-entry-page',
  imports: [ButtonRed],
  templateUrl: './data-entry-page.app.html',
  styleUrl: './data-entry-page.app.css',
})

export class DataEntryPage {
  private readonly router = inject(Router);

  readonly options: MenuOption[] = [
    { label: 'Digitación del Horario', route: '/data/schedule-entry' },
    { label: 'Publicar Eficiencia', route: '/data/publish-efficiency' },
    { label: 'Publicar Horario', route: '/data/publish-schedule' },
    { label: 'Publicar Operador del Mes', route: '/data/operator-of-the-month' },
  ];

  open(option: MenuOption): void {
    // Enable navigation once the destination pages exist.
    console.log('Navigate to', option.route);
    // this.router.navigate([option.route]);
  }
}