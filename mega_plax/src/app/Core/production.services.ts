import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../environments/environment.development';
import { Production } from '../models/production';
import { ApiResponse } from '../models/api-responses';

@Injectable({
  providedIn: 'root'
})

export class ProductionService {

  private http = inject(HttpClient);

  private apiUrl = `${environment.apiUrl}/productions`;


  getLastFiveDays(): Observable<ApiResponse<number[]>> {
    return this.http.get<ApiResponse<number[]>>(
         `${this.apiUrl}/last-five-days`
    )
  }

  



























  
  // Obtener todas las producciones
  getAll(): Observable<Production[]> {
    return this.http.get<Production[]>(this.apiUrl);
  }

  // Obtener una producción por ID
  getById(id: number): Observable<Production> {
    return this.http.get<Production>(`${this.apiUrl}/${id}`);
  }

  // Registrar una producción
  create(production: Production): Observable<Production> {
    return this.http.post<Production>(this.apiUrl, production);
  }

  // Actualizar una producción
  update(id: number, production: Production): Observable<Production> {
    return this.http.put<Production>(
      `${this.apiUrl}/${id}`,
      production
    );
  }

  // Eliminar una producción
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}