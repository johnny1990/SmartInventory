import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

import { debounceTime, distinctUntilChanged } from 'rxjs';

import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';

import { Product as ProductService } from './services/product';
import { Product as ProductModel } from './models/product.model';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatProgressSpinnerModule,
    MatFormFieldModule,
    MatInputModule,
    MatPaginatorModule
  ],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  private readonly productService = inject(ProductService);

  readonly displayedColumns = [
    'name',
    'sku',
    'categoryName',
    'price',
    'quantityInStock'
  ];

  readonly searchControl = new FormControl('', {
    nonNullable: true
  });

  products: ProductModel[] = [];

  pageIndex = 0;
  pageSize = 10;
  totalItems = 0;

  loading = false;
  errorMessage = '';

  ngOnInit(): void {

    this.loadProducts();

    this.searchControl.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged()
      )
      .subscribe(search => {
        this.pageIndex = 0;
        this.loadProducts(search);
      });
  }

  loadProducts(search = this.searchControl.value): void {

    this.loading = true;
    this.errorMessage = '';

    this.productService.getProducts({
      search: search || undefined,
      page: this.pageIndex + 1,
      pageSize: this.pageSize
    }).subscribe({
      next: result => {
        this.products = result.items;
        this.totalItems = result.totalItems;
        this.loading = false;
      },
      error: error => {
        console.error('Error loading products:', error);

        this.errorMessage = 'Unable to load products.';
        this.loading = false;
      }
    });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;

    this.loadProducts();
  }
}
