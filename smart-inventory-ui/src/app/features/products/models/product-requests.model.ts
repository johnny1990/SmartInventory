export interface CreateProductRequest {
  name: string;
  sku: string;
  price: number;
  quantityInStock: number;
  categoryId: string;
}

export interface UpdateProductRequest {
  id: string;
  name: string;
  sku: string;
  price: number;
}