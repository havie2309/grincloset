import { Component } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BasketService } from '../../core/services/basket';
import { AuthService } from '../../core/services/auth';

interface NavShortcut {
  label: string;
  section?: 'women' | 'men' | 'jewelry' | 'other';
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
    { label: 'Home' },
    { label: 'Women', section: 'women' },
    { label: 'Men', section: 'men' },
    { label: 'Jewelry', section: 'jewelry' },
    { label: 'Other', section: 'other' }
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
        section: this.activeSection
      }
    });
  }

  openShortcut(shortcut: NavShortcut) {
    this.router.navigate(['/shop'], {
      queryParams: {
        page: 1,
        search: null,
        brand: null,
        category: null,
        sort: null,
        section: shortcut.section || null
      }
    });
  }

  isShortcutActive(shortcut: NavShortcut): boolean {
    return shortcut.section ? shortcut.section === this.activeSection : !this.activeSection;
  }

  private get activeSection(): string | null {
    return this.router.parseUrl(this.router.url).queryParams['section'] ?? null;
  }
}
