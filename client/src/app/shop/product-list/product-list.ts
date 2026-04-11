import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Product, ProductQueryParams } from '../../models/product';
import { ProductService } from '../../core/services/product';
import { ProductCard } from '../product-card/product-card';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ProductCard],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss'
})
export class ProductList implements OnInit {
  readonly CATEGORIES = ['Clothes', 'Bags', 'School', 'Kitchen Stuff', 'Appliances'];

  products: Product[] = [];
  totalCount = 0;
  loading = false;
  skeletons = Array(8);

  queryParams: ProductQueryParams = {
    pageIndex: 1,
    pageSize: 12,
    search: '',
    brand: '',
    category: '',
    minPrice: null,
    maxPrice: null,
    sort: ''
  };

  constructor(
    private productService: ProductService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit() {
    this.route.queryParams.subscribe(params => {
      this.queryParams = {
        pageIndex: params['page'] ? +params['page'] : 1,
        pageSize: 12,
        search: params['search'] ?? '',
        brand: '',
        category: params['category'] ?? '',
        minPrice: null,
        maxPrice: null,
        sort: params['sort'] === 'name' ? 'name' : ''
      };
      this.loadProducts();
    });
  }

  get resultsCountText(): string {
    return `${this.totalCount} item${this.totalCount !== 1 ? 's' : ''}`;
  }

  get categoriesCount(): number {
    return this.CATEGORIES.length;
  }

  get activeCategoryLabel(): string {
    return this.queryParams.category || 'All items';
  }

  get hasActiveFilters(): boolean {
    return Boolean(
      this.queryParams.search ||
      this.queryParams.category ||
      this.queryParams.sort ||
      this.queryParams.pageIndex > 1
    );
  }

  loadProducts() {
    this.loading = true;
    this.productService.getProducts(this.queryParams).subscribe({
      next: res => {
        this.products = res.data;
        this.totalCount = res.totalCount;
        this.loading = false;
      },
      error: err => {
        console.error('API error:', err);
        this.loading = false;
      }
    });
  }

  runSearch() {
    this.queryParams.pageIndex = 1;
    this.updateUrl();
  }

  onSearch(term: string) {
    this.queryParams.search = term;
    this.queryParams.pageIndex = 1;
  }

  onSort(val: string) {
    this.queryParams.sort = val;
    this.queryParams.pageIndex = 1;
    this.updateUrl();
  }

  onCategoryChange(val: string) {
    this.queryParams.category = val;
    this.queryParams.pageIndex = 1;
    this.updateUrl();
  }

  onPageChange(p: number) {
    this.queryParams.pageIndex = p;
    this.updateUrl();
  }

  clearFilters() {
    this.queryParams = {
      ...this.queryParams,
      pageIndex: 1,
      search: '',
      category: '',
      sort: ''
    };
    this.updateUrl();
  }

  private updateUrl(): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {
        page: this.queryParams.pageIndex > 1 ? this.queryParams.pageIndex : null,
        search: this.queryParams.search || null,
        category: this.queryParams.category || null,
        sort: this.queryParams.sort || null
      }
    });
  }
}
