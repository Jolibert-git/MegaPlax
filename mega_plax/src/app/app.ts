import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ButtonRed } from './Pages/Component/shared/button-red/button-red';
import { InputRed } from './Pages/Component/shared/input-red/input-red';
import { FormsModule } from '@angular/forms';
import { Navbar } from './Pages/Component/shared/navbar/navbar';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Navbar, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {
  protected readonly title = signal('mega_plax');

  guardando = false;

  usuario = '';
  clave = '';

  guardar(): void {
    console.log('Click en guardar', this.usuario, this.clave);
  }

}


