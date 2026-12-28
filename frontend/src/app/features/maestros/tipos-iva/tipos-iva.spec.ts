import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TiposIva } from './tipos-iva';

describe('TiposIva', () => {
  let component: TiposIva;
  let fixture: ComponentFixture<TiposIva>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TiposIva],
    }).compileComponents();

    fixture = TestBed.createComponent(TiposIva);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
