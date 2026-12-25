import { Component, OnInit, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { ProductoService } from '../../../core/services/producto.service';
import { CategoriaService } from '../../../core/services/categoria.service';
import { AuthService } from '../../../core/services/auth.service';
import { PagedResult, Producto, ProductoFiltros } from '../../../core/models/producto.models';
import { Categoria } from '../../../core/models/categoria.models';
import { mensajeError } from '../../../core/utils/api-error';

@Component({
  selector: 'app-producto-list',
  imports: [FormsModule, DecimalPipe, RouterLink],
  templateUrl: './producto-list.html',
  styleUrl: './producto-list.scss'
})
export class ProductoList implements OnInit {
  private productoService = inject(ProductoService);
  private categoriaService = inject(CategoriaService);
  private auth = inject(AuthService);

  // Solo Admin y Almacen pueden crear o modificar productos
  puedeEditar = this.auth.tieneRol('Admin', 'Almacen');

  resultado = signal<PagedResult<Producto> | null>(null);
  categorias = signal<Categoria[]>([]);
  cargando = signal(false);
  error = signal<string | null>(null);

  // Filtros actuales (se enlazan con el formulario de búsqueda)
  filtros: ProductoFiltros = {
    buscar: '',
    codigoCategoria: '',
    soloActivos: true,
    bajoMinimos: false,
    ordenarPor: 'codigo',
    ascendente: true,
    pagina: 1,
    tamanoPagina: 10
  };

  ngOnInit(): void {
    this.categoriaService.getCategorias().subscribe(c => this.categorias.set(c));
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);

    this.productoService.getProductos(this.filtros).subscribe({
      next: r => {
        this.resultado.set(r);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.error.set(mensajeError(e, 'No se han podido cargar los productos.'));
        this.cargando.set(false);
      }
    });
  }

  // Al buscar o cambiar un filtro, se vuelve a la primera página
  buscar(): void {
    this.filtros.pagina = 1;
    this.cargar();
  }

  // Clic en una cabecera: ordena por esa columna; si ya lo estaba, invierte el orden
  ordenar(columna: string): void {
    if (this.filtros.ordenarPor === columna) {
      this.filtros.ascendente = !this.filtros.ascendente;
    } else {
      this.filtros.ordenarPor = columna;
      this.filtros.ascendente = true;
    }
    this.buscar();
  }

  irAPagina(pagina: number): void {
    const total = this.resultado()?.totalPaginas ?? 1;
    if (pagina < 1 || pagina > total) {
      return;
    }
    this.filtros.pagina = pagina;
    this.cargar();
  }

  // Flecha que se muestra junto a la columna ordenada
  flecha(columna: string): string {
    if (this.filtros.ordenarPor !== columna) {
      return '';
    }
    return this.filtros.ascendente ? '▲' : '▼';
  }
}
