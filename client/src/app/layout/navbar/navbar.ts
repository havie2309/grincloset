import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BasketService } from '../../core/services/basket';
import { AuthService } from '../../core/services/auth';

interface NavShortcut {
  label: string;
  category: string;
}

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss'
})
export class Navbar {
  readonly navShortcuts: NavShortcut[] = [
    { label: 'Clothes', category: 'Clothes' },
    { label: 'Bags', category: 'Bags' },
    { label: 'School', category: 'School' },
    { label: 'Kitchen Stuff', category: 'Kitchen Stuff' },
    { label: 'Appliance', category: 'Appliances' }
  ];

  constructor(
    private router: Router,
    public basketService: BasketService,
    public authService: AuthService
  ) {}

  runSearch(term: string) {
    const search = term.trim();
    this.router.navigate(['/shop'], {
      queryParams: {
        page: 1,
        search: search || null,
        category: this.activeCategory
      }
    });
  }

  openShortcut(shortcut: NavShortcut) {
    this.router.navigate(['/shop'], {
      queryParams: {
        page: 1,
        search: null,
        brand: null,
        category: shortcut.category,
        sort: null
      }
    });
  }

  isShortcutActive(shortcut: NavShortcut): boolean {
    return shortcut.category === this.activeCategory;
  }

  isHomeActive(): boolean {
    const currentSegments = this.router.parseUrl(this.router.url).root.children['primary']?.segments ?? [];
    const isShopRoot = currentSegments.length === 1 && currentSegments[0].path === 'shop';

    return isShopRoot && !this.activeCategory && !this.activeSearch && !this.activeSort;
  }

  private get activeCategory(): string | null {
    return this.router.parseUrl(this.router.url).queryParams['category'] ?? null;
  }

  private get activeSearch(): string | null {
    return this.router.parseUrl(this.router.url).queryParams['search'] ?? null;
  }

  private get activeSort(): string | null {
    return this.router.parseUrl(this.router.url).queryParams['sort'] ?? null;
  }
}
