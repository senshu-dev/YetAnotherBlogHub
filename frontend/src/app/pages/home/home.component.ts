import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api/api.service';
import { ArticleListItem, PagedResult } from '../../core/api/models';
import { ArticleCardComponent } from '../../shared/article-card/article-card.component';
import { PaginationComponent } from '../../shared/pagination/pagination.component';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-home',
  imports: [ArticleCardComponent, PaginationComponent, RouterLink],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  readonly auth = inject(AuthService);

  readonly isMine = signal(this.route.snapshot.data['mine'] === true);
  readonly result = signal<PagedResult<ArticleListItem> | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);

  readonly page = signal(0);
  readonly size = 10;
  readonly search = signal('');
  readonly sortBy = signal('createdAt');
  readonly sortDirection = signal<'asc' | 'desc'>('desc');

  constructor() {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    const query = {
      page: this.page(),
      size: this.size,
      search: this.search(),
      sortBy: this.sortBy(),
      sortDirection: this.sortDirection()
    };

    const request = this.isMine()
      ? this.api.getMyArticles(query)
      : this.api.getArticles(query);

    request.subscribe({
      next: (result) => {
        this.result.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load articles. Check that the API is running.');
        this.loading.set(false);
      }
    });
  }

  applySearch(): void {
    this.page.set(0);
    this.load();
  }

  updateSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  updateSortBy(event: Event): void {
    this.sortBy.set((event.target as HTMLSelectElement).value);
    this.page.set(0);
    this.load();
  }

  updateDirection(event: Event): void {
    this.sortDirection.set((event.target as HTMLSelectElement).value as 'asc' | 'desc');
    this.page.set(0);
    this.load();
  }

  goToPage(page: number): void {
    this.page.set(page);
    this.load();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }
}
