import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PedidoVentaDetalle } from './pedido-venta-detalle';

describe('PedidoVentaDetalle', () => {
  let component: PedidoVentaDetalle;
  let fixture: ComponentFixture<PedidoVentaDetalle>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PedidoVentaDetalle],
    }).compileComponents();

    fixture = TestBed.createComponent(PedidoVentaDetalle);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
