import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PedidoCompraDetalle } from './pedido-compra-detalle';

describe('PedidoCompraDetalle', () => {
  let component: PedidoCompraDetalle;
  let fixture: ComponentFixture<PedidoCompraDetalle>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PedidoCompraDetalle],
    }).compileComponents();

    fixture = TestBed.createComponent(PedidoCompraDetalle);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
