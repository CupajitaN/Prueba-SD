import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Usuario } from '../models/usuario';


@Injectable({ providedIn: 'root' })
export class UsuarioService {
private apiUrl = 'https://localhost:7057/api/usuario'; 


constructor(private http: HttpClient) {}


getUsuarios(): Observable<Usuario[]> {
return this.http.get<Usuario[]>(this.apiUrl);
}
}