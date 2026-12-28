import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { Product } from './product.model';
import { ProductComponent } from './product.component';
import { ProductService } from './product.service';

const products: Product[] = [
  { id: 1, name: 'Product 1', image: 'one.jpg', description: 'First' },
  { id: 2, name: 'Product 2', image: 'two.jpg', description: 'Second' },
];

describe('ProductComponent', () => {
  const getProducts = vi.fn<ProductService['getProducts']>();
  let fixture: ComponentFixture<ProductComponent>;

  const text = () => (fixture.nativeElement as HTMLElement).textContent;

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(ProductComponent);
    await fixture.whenStable();
  }

  beforeEach(() => {
    getProducts.mockReset();
    TestBed.configureTestingModule({
      providers: [{ provide: ProductService, useValue: { getProducts } }],
    });
  });

  it('shows every product', async () => {
    getProducts.mockReturnValue(of(products));
    await render();

    expect(fixture.nativeElement.querySelectorAll('.card').length).toBe(2);
    expect(text()).toContain('Product 1');
    expect(text()).toContain('Product 2');
  });

  it('says so when there are no products', async () => {
    getProducts.mockReturnValue(of([]));
    await render();

    expect(text()).toContain('There are no products yet.');
  });

  it('explains a failed request and can try again', async () => {
    getProducts.mockReturnValueOnce(throwError(() => new Error('offline')));
    await render();
    expect(text()).toContain('could not be loaded');

    getProducts.mockReturnValue(of(products));
    fixture.nativeElement.querySelector('button').click();
    await fixture.whenStable();

    expect(text()).toContain('Product 1');
  });
});
