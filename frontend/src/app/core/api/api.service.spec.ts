import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ApiService } from './api.service';
import { environment } from '../../../environments/environment';

describe('ApiService', () => {
  let service: ApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(ApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('requests a paged article list with query parameters', () => {
    service.getArticles({
      page: 2,
      size: 10,
      search: 'redis',
      sortBy: 'title',
      sortDirection: 'asc'
    }).subscribe();

    const request = http.expectOne(
      (candidate) => candidate.url === `${environment.apiUrl}/articles`
    );

    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('page')).toBe('2');
    expect(request.request.params.get('size')).toBe('10');
    expect(request.request.params.get('search')).toBe('redis');
    expect(request.request.params.get('sortBy')).toBe('title');
    expect(request.request.params.get('sortDirection')).toBe('asc');

    request.flush({ items: [], page: 2, size: 10, total: 0, totalPages: 0 });
  });

  it('posts a comment to the article endpoint', () => {
    service.createComment('article-id', { content: 'Useful' }).subscribe();

    const request = http.expectOne(`${environment.apiUrl}/article/article-id/comments`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ content: 'Useful' });

    request.flush('comment-id');
  });
});
