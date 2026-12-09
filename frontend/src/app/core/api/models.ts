export interface Tag {
  id: string;
  name: string;
}

export interface Comment {
  id: string;
  userId: string;
  author: string;
  content: string;
  createdAt: string;
}

export interface ArticleListItem {
  id: string;
  userId: string;
  title: string;
  details: string | null;
  createdAt: string;
  updatedAt: string | null;
  author: string;
  tags: Tag[];
}

export interface ArticleDetails extends ArticleListItem {
  comments: Comment[];
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  size: number;
  total: number;
  totalPages: number;
}

export interface ArticleQuery {
  page: number;
  size: number;
  search?: string;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
}

export interface CreateArticleRequest {
  title: string;
  details?: string | null;
}

export interface UpdateArticleRequest {
  title: string;
  details?: string | null;
}

export interface CreateCommentRequest {
  content: string;
}

export interface CreateTagRequest {
  name: string;
}
