export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  imageUrl: string | null;
  brand?: string;
  category?: string;
  workflowStatus?: ProductWorkflowStatus;
  submittedByEmail?: string | null;
}

export type ProductWorkflowStatus =
  | 'PendingReview'
  | 'ApprovedForDropoff'
  | 'ReceivedPendingUpload'
  | 'Live'
  | 'Rejected';

export interface ProductImageSuggestion {
  name: string;
  description: string;
  category: string;
  brand: string;
  section: string;
  confidence: number;
  reasoning: string;
}

export interface Pagination<T> {
  page: number;
  pageSize: number;
  totalCount: number;
  data: T[];
}

export interface ProductFilters {
  brands: string[];
  categories: string[];
}

export interface ProductQueryParams {
  pageIndex: number;
  pageSize: number;
  search: string;
  brand: string;
  category: string;
  minPrice: number | null;
  maxPrice: number | null;
  sort: string;
}

export interface ProductWorkflowUpdate {
  workflowStatus: ProductWorkflowStatus;
}
