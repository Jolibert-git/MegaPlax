import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface MenuOption {
  label: string; // text shown to the user
  route: string;
  exact?: boolean; // highlight only when the URL matches exactly
}

@Component({
  selector: 'app-navbar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {
  readonly title = 'Megaplax';

  readonly options: MenuOption[] = [
    { label: 'Inicio', route: '/', exact: true },
    { label: 'Supervisor', route: '/supervisor' },
    { label: 'Anotador', route: '/annotator' },
    { label: 'Digitación', route: '/data' },
  ];
}