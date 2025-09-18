import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UsuarioService } from '../../services/usuario.service';
import { Usuario } from '../../models/usuario';

@Component({
  selector: 'app-usuarios',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './usuarios.component.html',
  styleUrls: ['./usuarios.component.css']
})
export class UsuariosComponent {
  usuarios: Usuario[] = [];
  cargando = false;
  error: string | null = null;

  sortDirection: 'asc' | 'desc' = 'desc';

  constructor(private usuarioService: UsuarioService) {}

  get usuariosOrdenados(): Usuario[] {
    return [...this.usuarios].sort((a, b) =>
      this.sortDirection === 'asc' ? a.id - b.id : b.id - a.id
    );
  }

  toggleSortId(): void {
    this.sortDirection = this.sortDirection === 'asc' ? 'desc' : 'asc';
  }

  buscar(): void {
    this.cargando = true; this.error = null;
    this.usuarioService.getUsuarios().subscribe({
      next: d => { this.usuarios = d; this.cargando = false; },
      error: e => { this.error = 'No se pudo cargar la información'; console.error(e); this.cargando = false; }
    });
  }
}
