import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../../environments/environment';

import { Product as ProductModel } from '../models/product.model';
import { PagedResult } from '../models/paged-result.model';
import {
  CreateProductRequest,
  UpdateProductRequest
} from '../models/product-requests.model';
import { ProductSearchParameters } from '../models/product-search-parameters.model';

@Injectable({
  providedIn: 'root'
})
export class Product {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Products`;

  getProducts(
    parameters: ProductSearchParameters = {}
  ): Observable<PagedResult<ProductModel>> {

    let params = new HttpParams();

    Object.entries(parameters).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, value.toString());
      }
    });

    return this.http.get<PagedResult<ProductModel>>(
      this.apiUrl,
      { params }
    );
  }

  getProductById(id: string): Observable<ProductModel> {
    return this.http.get<ProductModel>(`${this.apiUrl}/${id}`);
  }

  createProduct(request: CreateProductRequest): Observable<string> {
    return this.http.post<string>(this.apiUrl, request);
  }

  updateProduct(request: UpdateProductRequest): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/${request.id}`,
      request
    );
  }

  deleteProduct(id: string): Observable<boolean> {
    return this.http.delete<boolean>(`${this.apiUrl}/${id}`);
  }
}