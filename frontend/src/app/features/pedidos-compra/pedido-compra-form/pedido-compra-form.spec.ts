import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PedidoCompraForm } from './pedido-compra-form';

describe('PedidoCompraForm', () => {
  let component: PedidoCompraForm;
  let fixture: ComponentFixture<PedidoCompraForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PedidoCompraForm],
    }).compileComponents();

    fixture = TestBed.createComponent(PedidoCompraForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
