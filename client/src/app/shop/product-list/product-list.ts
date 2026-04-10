import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Product, ProductFilters, ProductQueryParams } from '../../models/product';
import { ProductService } from '../../core/services/product';
import { ProductCard } from '../product-card/product-card';

interface CollectionTile {
  label: string;
  caption: string;
  search: string;
  short: string;
}

interface ShowcaseBlueprint {
  title: string;
  eyebrow: string;
  meta: string;
  search: string;
}

type ShopSection = 'home' | 'women' | 'men' | 'jewelry' | 'other';

interface SectionConfig {
  navLabel: string;
  dealEyebrow: string;
  dealLabel: string;
  featureTag: string;
  featureCta: string;
  featureLabel: string;
  heroKicker: string;
  heroTitle: string;
  heroDescription: string;
  searchPlaceholder: string;
  searchButton: string;
  badgeLabel: string;
  toolbarLabel: string;
  toolbarHeading: string;
  emptyStateTitle: string;
  emptyStateText: string;
  spotlightTags: string[];
  collectionTiles: CollectionTile[];
  showcase: ShowcaseBlueprint[];
  topCategories: string[];
  preferredTerms: string[];
  itemNote: string;
}

const SECTION_CONFIGS: Record<ShopSection, SectionConfig> = {
  home: {
    navLabel: 'Home',
    dealEyebrow: "Editor's Pick",
    dealLabel: 'Styled for right now',
    featureTag: 'Donation feature',
    featureCta: 'View the feature',
    featureLabel: 'Best Seller',
    heroKicker: 'Donation Picks',
    heroTitle: 'A bold storefront layout with a softer red finish.',
    heroDescription: 'Browse the catalog, discover donation-ready items, and move through the collection with a cleaner editorial layout.',
    searchPlaceholder: 'Search jackets, denim, dresses, or statement pieces...',
    searchButton: 'Browse Items',
    badgeLabel: 'Featured Item',
    toolbarLabel: 'Marketplace results',
    toolbarHeading: 'All donation items in one place',
    emptyStateTitle: 'Loading feature',
    emptyStateText: 'Pulling together the top red edit for you.',
    spotlightTags: ['Campus Core', 'After Class', 'Study Standard', 'School Supply Drive'],
    collectionTiles: [
      { label: 'Dress Edit', caption: 'Soft red', search: 'dress', short: 'DR' },
      { label: 'Winter Wear', caption: 'Street layer', search: 'coat', short: 'WW' },
      { label: 'Glasses & Lens', caption: 'Sharp finish', search: 'glasses', short: 'GL' },
      { label: 'Shorts & Jeans', caption: 'Weekend fit', search: 'denim', short: 'SJ' }
    ],
    showcase: [
      { title: 'New Arrivals', eyebrow: 'Fresh drop', meta: 'Just in', search: 'new arrivals' },
      { title: 'Trending', eyebrow: 'Most wanted', meta: 'Going fast', search: 'trending' },
      { title: 'Top Rated', eyebrow: 'Editor notes', meta: 'Closet staple', search: 'top rated' }
    ],
    topCategories: ['Outerwear', 'Dresses', 'Jewelry', 'Shoes', 'Bags'],
    preferredTerms: [],
    itemNote: 'Donation item'
  },
  women: {
    navLabel: 'Women',
    dealEyebrow: "Women's Edit",
    dealLabel: 'Curated for softer looks',
    featureTag: 'Women feature',
    featureCta: 'Explore Women',
    featureLabel: 'Women Spotlight',
    heroKicker: 'Women',
    heroTitle: 'A lighter, more editorial page for skirts, dresses, and soft layers.',
    heroDescription: 'This women section leans into polished shapes, softer cards, and a boutique-style flow for everyday donated pieces.',
    searchPlaceholder: 'Search skirts, dresses, cardigans, or polished tops...',
    searchButton: 'Explore Women',
    badgeLabel: 'Women Highlight',
    toolbarLabel: "Women's page",
    toolbarHeading: 'Styled for softer silhouettes',
    emptyStateTitle: 'Loading women edit',
    emptyStateText: 'Curating the softer layers and polished pieces now.',
    spotlightTags: ['Skirts', 'Cardigans', 'Dresses', 'Soft Layers'],
    collectionTiles: [
      { label: 'Skirt Edit', caption: 'Pleated staples', search: 'skirt', short: 'SK' },
      { label: 'Soft Layers', caption: 'Cozy cardigans', search: 'cardigan', short: 'SL' },
      { label: 'Dress Picks', caption: 'Easy shapes', search: 'dress', short: 'DR' },
      { label: 'Polished Tops', caption: 'Everyday fit', search: 'shirt', short: 'TP' }
    ],
    showcase: [
      { title: 'Day Looks', eyebrow: 'Women edit', meta: 'Soft shape', search: 'dress' },
      { title: 'Layering', eyebrow: 'Styled now', meta: 'Light extra', search: 'cardigan' },
      { title: 'Closer Look', eyebrow: 'Polished', meta: 'Easy match', search: 'skirt' }
    ],
    topCategories: ['Uniform Essentials', 'Everyday Layers', 'Accessories', 'Outerwear', 'Bags & Shoes'],
    preferredTerms: ['dress', 'skirt', 'cardigan', 'henley', 'button-up'],
    itemNote: 'Women edit'
  },
  men: {
    navLabel: 'Men',
    dealEyebrow: "Men's Edit",
    dealLabel: 'Sharper and cleaner',
    featureTag: 'Men feature',
    featureCta: 'Explore Men',
    featureLabel: 'Men Spotlight',
    heroKicker: 'Men',
    heroTitle: 'A stronger, cleaner page built for polos, jackets, and easy layers.',
    heroDescription: 'This men section uses firmer spacing and a more structured feel around polos, uniform bottoms, hoodies, and jackets.',
    searchPlaceholder: 'Search polos, pants, hoodies, jackets, or uniform staples...',
    searchButton: 'Explore Men',
    badgeLabel: 'Men Highlight',
    toolbarLabel: "Men's page",
    toolbarHeading: 'Built around sharper staples',
    emptyStateTitle: 'Loading men edit',
    emptyStateText: 'Pulling the sharper layers and uniform pieces into place.',
    spotlightTags: ['Polos', 'Pants', 'Hoodies', 'Jackets'],
    collectionTiles: [
      { label: 'Polo Picks', caption: 'Classic tops', search: 'polo', short: 'PO' },
      { label: 'Uniform Bottoms', caption: 'Clean lines', search: 'pants', short: 'UB' },
      { label: 'Daily Layers', caption: 'Hoodies', search: 'hoodie', short: 'DL' },
      { label: 'Outerwear', caption: 'Jackets first', search: 'jacket', short: 'OW' }
    ],
    showcase: [
      { title: 'Uniform Picks', eyebrow: 'Men edit', meta: 'School-ready', search: 'polo' },
      { title: 'Daily Layers', eyebrow: 'Built now', meta: 'Easy wear', search: 'hoodie' },
      { title: 'Clean Finish', eyebrow: 'Structured', meta: 'Sharper look', search: 'jacket' }
    ],
    topCategories: ['Uniform Essentials', 'Outerwear', 'Everyday Layers', 'Bags & Shoes', 'Accessories'],
    preferredTerms: ['polo', 'pants', 'jogger', 'hoodie', 'jacket', 'loafer'],
    itemNote: 'Men edit'
  },
  jewelry: {
    navLabel: 'Jewelry',
    dealEyebrow: 'Jewelry Edit',
    dealLabel: 'Details first',
    featureTag: 'Jewelry feature',
    featureCta: 'Explore Jewelry',
    featureLabel: 'Detail Spotlight',
    heroKicker: 'Jewelry',
    heroTitle: 'A finer page treatment for accessories, accents, and finishing touches.',
    heroDescription: 'This jewelry section shifts into a lighter, detail-first layout for ties, scarves, beanies, and small donated extras.',
    searchPlaceholder: 'Search accessories, scarves, ties, beanies, or finishing touches...',
    searchButton: 'Explore Jewelry',
    badgeLabel: 'Detail Highlight',
    toolbarLabel: 'Jewelry page',
    toolbarHeading: 'Focused on finishing touches',
    emptyStateTitle: 'Loading jewelry edit',
    emptyStateText: 'Setting the finer details and accent pieces in place.',
    spotlightTags: ['Accessories', 'Scarves', 'Beanies', 'Ties'],
    collectionTiles: [
      { label: 'Accent Picks', caption: 'Small details', search: 'accessories', short: 'AC' },
      { label: 'Neckwear', caption: 'Scarves and ties', search: 'tie', short: 'NW' },
      { label: 'Winter Details', caption: 'Beanies first', search: 'beanie', short: 'WD' },
      { label: 'Daily Extras', caption: 'Easy add-ons', search: 'sock', short: 'DE' }
    ],
    showcase: [
      { title: 'Finishing Touches', eyebrow: 'Detail edit', meta: 'Accent piece', search: 'scarf' },
      { title: 'Soft Accents', eyebrow: 'Jewelry view', meta: 'Small finish', search: 'beanie' },
      { title: 'Giftable Picks', eyebrow: 'Closer look', meta: 'Easy add-on', search: 'tie' }
    ],
    topCategories: ['Accessories', 'Everyday Layers', 'Bags & Shoes', 'Uniform Essentials', 'Outerwear'],
    preferredTerms: ['tie', 'scarf', 'beanie', 'sock', 'accessory'],
    itemNote: 'Detail piece'
  },
  other: {
    navLabel: 'Other',
    dealEyebrow: 'Other Finds',
    dealLabel: 'Utility and extras',
    featureTag: 'Other feature',
    featureCta: 'Explore Other',
    featureLabel: 'Other Spotlight',
    heroKicker: 'Other',
    heroTitle: 'A practical page for bags, footwear, and everything outside the main lanes.',
    heroDescription: 'This other section takes a more utility-first direction for backpacks, totes, shoes, and all the extra pieces that round out the catalog.',
    searchPlaceholder: 'Search backpacks, totes, shoes, and all other extras...',
    searchButton: 'Explore Other',
    badgeLabel: 'Utility Highlight',
    toolbarLabel: 'Other page',
    toolbarHeading: 'Built around bags, footwear, and extras',
    emptyStateTitle: 'Loading other finds',
    emptyStateText: 'Gathering the utility pieces and extras into one edit.',
    spotlightTags: ['Backpacks', 'Totes', 'Shoes', 'Extras'],
    collectionTiles: [
      { label: 'Carry Goods', caption: 'Backpacks first', search: 'backpack', short: 'CG' },
      { label: 'Daily Utility', caption: 'Practical extras', search: 'tote', short: 'DU' },
      { label: 'Footwear', caption: 'Shoes and loafers', search: 'sneakers', short: 'FW' },
      { label: 'Extra Finds', caption: 'Everything else', search: 'other', short: 'XF' }
    ],
    showcase: [
      { title: 'Carry Picks', eyebrow: 'Utility edit', meta: 'On the move', search: 'backpack' },
      { title: 'Daily Utility', eyebrow: 'Other finds', meta: 'Practical', search: 'tote' },
      { title: 'Extra Finds', eyebrow: 'Closer look', meta: 'Outside the lane', search: 'shoes' }
    ],
    topCategories: ['Bags & Shoes', 'Accessories', 'Outerwear', 'Uniform Essentials', 'Everyday Layers'],
    preferredTerms: ['backpack', 'tote', 'sneaker', 'loafer', 'shoes', 'bag'],
    itemNote: 'Utility piece'
  }
};

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule, ProductCard],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss'
})
export class ProductList implements OnInit {
  currentSection: ShopSection = 'home';
  products: Product[] = [];
  totalCount = 0;
  loading = false;
  skeletons = Array(8);

  filters: ProductFilters = {
    brands: [],
    categories: []
  };

  queryParams: ProductQueryParams = {
    pageIndex: 1,
    pageSize: 8,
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
    this.loadFilters();

    this.route.queryParams.subscribe(params => {
      this.currentSection = this.parseSection(params['section']);
      const rawCategory = params['category'] ?? '';
      this.queryParams = {
        pageIndex: params['page'] ? +params['page'] : 1,
        pageSize: params['pageSize'] ? +params['pageSize'] : 8,
        search: params['search'] ?? '',
        brand: params['brand'] ?? '',
        category: rawCategory || this.defaultCategoryForSection(this.currentSection),
        minPrice: null,
        maxPrice: null,
        sort: params['sort'] === 'name' ? 'name' : ''
      };

      this.loadProducts();
    });
  }

  get sectionConfig(): SectionConfig {
    return SECTION_CONFIGS[this.currentSection];
  }

  get collectionTiles(): CollectionTile[] {
    return this.sectionConfig.collectionTiles;
  }

  get heroProduct(): Product | null {
    return this.curatedProducts[0] ?? this.products[0] ?? null;
  }

  get topCategories(): string[] {
    const fallback = this.sectionConfig.topCategories;
    const source = this.filters.categories.length ? this.filters.categories : fallback;
    return source.slice(0, 5);
  }

  get spotlightBrands(): string[] {
    const fallback = this.sectionConfig.spotlightTags;
    const source = this.currentSection === 'home' && this.filters.brands.length
      ? this.filters.brands
      : fallback;
    return source.slice(0, 4);
  }

  get showcaseColumns() {
    return this.sectionConfig.showcase.map((blueprint, index) => ({
      ...blueprint,
      items: this.getProductWindow(index * 3, 3, this.curatedProducts)
    }));
  }

  get activeFilterSummary(): string[] {
    const summary: string[] = [];
    if (this.currentSection !== 'home') summary.push(`Page: ${this.sectionConfig.navLabel}`);
    if (this.queryParams.search) summary.push(`Search: ${this.queryParams.search}`);
    if (this.queryParams.brand) summary.push(`Brand: ${this.queryParams.brand}`);
    if (this.queryParams.category) summary.push(`Category: ${this.queryParams.category}`);
    if (this.queryParams.sort === 'name') summary.push('Sort: Name A-Z');
    return summary;
  }

  get resultsCountText(): string {
    return `${this.totalCount} items live now`;
  }

  loadFilters() {
    this.productService.getFilters().subscribe({
      next: res => {
        this.filters = res;
      },
      error: err => console.error('Filter API error:', err)
    });
  }

  loadProducts() {
    this.loading = true;
    this.productService.getProducts(this.queryParams).subscribe({
      next: res => {
        this.products = [...res.data];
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

  updateUrl(): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {
        page: this.queryParams.pageIndex,
        pageSize: this.queryParams.pageSize,
        search: this.queryParams.search || null,
        brand: this.queryParams.brand || null,
        category: this.queryParams.category || null,
        minPrice: null,
        maxPrice: null,
        sort: this.queryParams.sort || null,
        section: this.currentSection === 'home' ? null : this.currentSection
      }
    });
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

  onBrandChange(val: string) {
    this.queryParams.brand = val;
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

  quickSearch(term: string) {
    this.queryParams.search = term;
    this.queryParams.pageIndex = 1;
    this.updateUrl();
  }

  quickCategory(category: string) {
    this.queryParams.category = category;
    this.queryParams.pageIndex = 1;
    this.updateUrl();
  }

  shortDescription(product: Product): string {
    const text = product.description?.trim() || 'Curated for a cleaner, sharper closet.';
    return text.length > 72 ? `${text.slice(0, 69)}...` : text;
  }

  availabilityLabel(product: Product): string {
    if (product.stockQuantity > 5) return 'Ready to request';
    if (product.stockQuantity > 0) return 'Limited availability';
    return 'Unavailable';
  }

  clearFilters() {
    this.queryParams = {
      ...this.queryParams,
      pageIndex: 1,
      search: '',
      brand: '',
      category: '',
      minPrice: null,
      maxPrice: null,
      sort: ''
    };
    this.updateUrl();
  }

  private getProductWindow(start: number, count: number, source: Product[] = this.curatedProducts): Product[] {
    if (!source.length) return [];

    const items: Product[] = [];
    for (let i = 0; i < count; i++) {
      items.push(source[(start + i) % source.length]);
    }
    return items;
  }

  private get curatedProducts(): Product[] {
    if (this.currentSection === 'home' || !this.products.length) return this.products;

    const ranked = this.products
      .map(product => ({
        product,
        score: this.scoreProduct(product)
      }))
      .sort((a, b) => b.score - a.score || a.product.id - b.product.id);

    return ranked[0]?.score ? ranked.map(entry => entry.product) : this.products;
  }

  private scoreProduct(product: Product): number {
    const terms = this.sectionConfig.preferredTerms;
    if (!terms.length) return 0;

    const text = `${product.name} ${product.description}`.toLowerCase();
    return terms.reduce((score, term, index) => (
      text.includes(term) ? score + (terms.length - index) * 2 : score
    ), 0);
  }

  private parseSection(value: string | null | undefined): ShopSection {
    if (value === 'women' || value === 'men' || value === 'jewelry' || value === 'other') {
      return value;
    }

    return 'home';
  }

  private defaultCategoryForSection(section: ShopSection): string {
    switch (section) {
      case 'jewelry':
        return 'Accessories';
      case 'other':
        return 'Bags & Shoes';
      default:
        return '';
    }
  }
}
