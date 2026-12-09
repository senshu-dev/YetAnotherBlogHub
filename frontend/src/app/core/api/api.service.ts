import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ArticleDetails,
  ArticleListItem,
  ArticleQuery,
  Comment,
  CreateArticleRequest,
  CreateCommentRequest,
  CreateTagRequest,
  PagedResult,
  Tag,
  UpdateArticleRequest
} from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  getArticles(query: ArticleQuery): Observable<PagedResult<ArticleListItem>> {
    return this.http.get<PagedResult<ArticleListItem>>(`${this.baseUrl}/articles`, {
      params: this.articleParams(query)
    });
  }

  getMyArticles(query: ArticleQuery): Observable<PagedResult<ArticleListItem>> {
    return this.http.get<PagedResult<ArticleListItem>>(`${this.baseUrl}/my-articles`, {
      params: this.articleParams(query)
    });
  }

  getArticle(id: string): Observable<ArticleDetails> {
    return this.http.get<ArticleDetails>(`${this.baseUrl}/article/${id}`);
  }

  createArticle(request: CreateArticleRequest): Observable<string> {
    return this.http.post<string>(`${this.baseUrl}/article/create`, request);
  }

  updateArticle(id: string, request: UpdateArticleRequest): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/article/${id}/update`, request);
  }

  deleteArticle(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/article/${id}/delete`);
  }

  createComment(articleId: string, request: CreateCommentRequest): Observable<string> {
    return this.http.post<string>(`${this.baseUrl}/article/${articleId}/comments`, request);
  }

  deleteComment(articleId: string, commentId: string): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/article/${articleId}/comments/${commentId}`
    );
  }

  getTags(): Observable<Tag[]> {
    return this.http.get<Tag[]>(`${this.baseUrl}/tags`);
  }

  getMyTags(): Observable<Tag[]> {
    return this.http.get<Tag[]>(`${this.baseUrl}/my-tags`);
  }

  createTag(request: CreateTagRequest): Observable<string> {
    return this.http.post<string>(`${this.baseUrl}/tag/create`, request);
  }

  deleteTag(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/tag/${id}/delete`);
  }

  linkTag(articleId: string, tagId: string): Observable<string> {
    return this.http.post<string>(`${this.baseUrl}/article/${articleId}/tags`, { tagId });
  }

  unlinkTag(articleId: string, tagId: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/article/${articleId}/tags/${tagId}`);
  }

  private articleParams(query: ArticleQuery): HttpParams {
    let params = new HttpParams()
      .set('page', query.page)
      .set('size', query.size);

    if (query.search?.trim()) {
      params = params.set('search', query.search.trim());
    }

    if (query.sortBy) {
      params = params.set('sortBy', query.sortBy);
    }

    if (query.sortDirection) {
      params = params.set('sortDirection', query.sortDirection);
    }

    return params;
  }
}
