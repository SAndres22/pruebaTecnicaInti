import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Persona } from 'src/app/models/persona';
import { ApiResponse } from 'src/app/shared/api-response';



@Injectable({
  providedIn: 'root'
})
export class PersonaService {

  private apiUrl = 'https://localhost:7278/api/Personas'; 

  constructor(private http: HttpClient) {}

  getAll(): Observable<ApiResponse<Persona[]>> {
    return this.http.get<ApiResponse<Persona[]>>(this.apiUrl);
  }

  // 🔹 Obtener persona por ID
  getById(id: number): Observable<ApiResponse<Persona>> {
    return this.http.get<ApiResponse<Persona>>(`${this.apiUrl}/${id}`);
  }

  // 🔹 Crear persona
  create(persona: Persona): Observable<ApiResponse<Persona>> {
    return this.http.post<ApiResponse<Persona>>(this.apiUrl, persona);
  }

  // 🔹 Editar persona
  update(id: number, persona: Persona): Observable<ApiResponse<Persona>> {
    return this.http.put<ApiResponse<Persona>>(`${this.apiUrl}/${id}`, persona);
  }

  // 🔹 Eliminar persona
  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.apiUrl}/${id}`);
  }
}
