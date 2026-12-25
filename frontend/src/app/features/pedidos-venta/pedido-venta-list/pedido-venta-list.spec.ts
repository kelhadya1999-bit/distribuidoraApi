import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PedidoVentaList } from './pedido-venta-list';

describe('PedidoVentaList', () => {
  let component: PedidoVentaList;
  let fixture: ComponentFixture<PedidoVentaList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PedidoVentaList],
    }).compileComponents();

    fixture = TestBed.createComponent(PedidoVentaList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
