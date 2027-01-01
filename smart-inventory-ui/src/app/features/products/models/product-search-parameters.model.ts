export interface ProductSearchParameters {
  search?: string;
  categoryId?: string;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  descending?: boolean;
  page?: number;
  pageSize?: number;
}