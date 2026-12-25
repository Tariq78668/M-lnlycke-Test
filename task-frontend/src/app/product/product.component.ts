import { Component, OnInit, inject, signal } from '@angular/core';
import { Product } from './product.model';
import { ProductService } from './product.service';

@Component({
  selector: 'app-product',
  templateUrl: './product.component.html',
  styleUrl: './product.component.css',
})
export class ProductComponent implements OnInit {
  private readonly productService = inject(ProductService);

  protected readonly products = signal<Product[]>([]);
  protected readonly status = signal<'loading' | 'ready' | 'failed'>('loading');

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.status.set('loading');
    this.productService.getProducts().subscribe({
      next: (products) => {
        this.products.set(products);
        this.status.set('ready');
      },
      error: () => this.status.set('failed'),
    });
  }
}
