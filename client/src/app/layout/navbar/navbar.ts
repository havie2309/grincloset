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
    { label: 'Jewlery', category: 'Jewlery' },
    { label: 'Kitchen Stuff', category: 'Kitchen Stuff' },
    { label: 'Application', category: 'Application' },
    { label: 'School', category: 'School' },
    { label: 'Other', category: 'Other' }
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

  private get activeCategory(): string | null {
    return this.router.parseUrl(this.router.url).queryParams['category'] ?? null;
  }
}
