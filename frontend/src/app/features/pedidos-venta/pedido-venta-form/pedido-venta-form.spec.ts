import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PedidoVentaForm } from './pedido-venta-form';

describe('PedidoVentaForm', () => {
  let component: PedidoVentaForm;
  let fixture: ComponentFixture<PedidoVentaForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PedidoVentaForm],
    }).compileComponents();

    fixture = TestBed.createComponent(PedidoVentaForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
