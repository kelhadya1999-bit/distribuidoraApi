import { ComponentFixture, TestBed } from '@angular/core/testing';
import { PedidoCompraList } from './pedido-compra-list';

describe('PedidoCompraList', () => {
  let component: PedidoCompraList;
  let fixture: ComponentFixture<PedidoCompraList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PedidoCompraList],
    }).compileComponents();

    fixture = TestBed.createComponent(PedidoCompraList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
