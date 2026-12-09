import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api/api.service';
import { ArticleDetails, Tag } from '../../core/api/models';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-article',
  imports: [DatePipe, ReactiveFormsModule, RouterLink],
  templateUrl: './article.component.html',
  styleUrl: './article.component.css'
})
export class ArticleComponent {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder);
  readonly auth = inject(AuthService);

  readonly article = signal<ArticleDetails | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly editing = signal(false);
  readonly myTags = signal<Tag[]>([]);

  readonly isOwner = computed(() =>
    this.article() !== null && this.article()!.userId === this.auth.userId()
  );

  readonly availableTags = computed(() => {
    const linked = new Set(this.article()?.tags.map((tag) => tag.id) ?? []);
    return this.myTags().filter((tag) => !linked.has(tag.id));
  });

  readonly editForm = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(100)]],
    details: ['', [Validators.maxLength(5000)]]
  });

  readonly commentForm = this.formBuilder.nonNullable.group({
    content: ['', [Validators.required, Validators.maxLength(1000)]]
  });

  readonly tagForm = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(30)]]
  });

  constructor() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) this.load(id);
  }

  load(id = this.article()?.id): void {
    if (!id) return;

    this.loading.set(true);
    this.error.set(null);

    this.api.getArticle(id).subscribe({
      next: (article) => {
        this.article.set(article);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Article not found or the API is unavailable.');
        this.loading.set(false);
      }
    });
  }

  signIn(): void {
    void this.auth.signinRedirect(this.router.url);
  }

  startEdit(): void {
    const article = this.article();
    if (!article) return;

    this.editForm.setValue({
      title: article.title,
      details: article.details ?? ''
    });
    this.editing.set(true);
    this.loadMyTags();
  }

  cancelEdit(): void {
    this.editing.set(false);
  }

  saveEdit(): void {
    const article = this.article();
    if (!article) return;

    if (this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    const value = this.editForm.getRawValue();

    this.api.updateArticle(article.id, {
      title: value.title.trim(),
      details: value.details.trim() || null
    }).subscribe({
      next: () => {
        this.editing.set(false);
        this.load(article.id);
      },
      error: () => this.error.set('Could not update the article.')
    });
  }

  deleteArticle(): void {
    const article = this.article();
    if (!article) return;

    if (!confirm('Delete this article and its comments?')) return;

    this.api.deleteArticle(article.id).subscribe({
      next: () => void this.router.navigate(['/']),
      error: () => this.error.set('Could not delete the article.')
    });
  }

  addComment(): void {
    const article = this.article();
    if (!article) return;

    if (this.commentForm.invalid) {
      this.commentForm.markAllAsTouched();
      return;
    }

    this.api.createComment(article.id, {
      content: this.commentForm.getRawValue().content.trim()
    }).subscribe({
      next: () => {
        this.commentForm.reset({ content: '' });
        this.load(article.id);
      },
      error: () => this.error.set('Could not post the comment.')
    });
  }

  deleteComment(commentId: string): void {
    const article = this.article();
    if (!article) return;

    if (!confirm('Delete this comment?')) return;

    this.api.deleteComment(article.id, commentId).subscribe({
      next: () => this.load(article.id),
      error: () => this.error.set('Could not delete the comment.')
    });
  }

  loadMyTags(): void {
    this.api.getMyTags().subscribe({
      next: (tags) => this.myTags.set(tags),
      error: () => this.myTags.set([])
    });
  }

  createTag(): void {
    if (this.tagForm.invalid) {
      this.tagForm.markAllAsTouched();
      return;
    }

    this.api.createTag({ name: this.tagForm.getRawValue().name.trim() }).subscribe({
      next: () => {
        this.tagForm.reset({ name: '' });
        this.loadMyTags();
      },
      error: () => this.error.set('Could not create the tag. It may already exist.')
    });
  }

  deleteTag(tagId: string): void {
    if (!confirm('Delete this tag? It will be removed from all articles.')) return;

    this.api.deleteTag(tagId).subscribe({
      next: () => {
        this.loadMyTags();
        this.load();
      },
      error: () => this.error.set('Could not delete the tag.')
    });
  }

  linkTag(tagId: string): void {
    const article = this.article();
    if (!article) return;

    this.api.linkTag(article.id, tagId).subscribe({
      next: () => {
        this.load(article.id);
        this.loadMyTags();
      },
      error: () => this.error.set('Could not attach the tag.')
    });
  }

  unlinkTag(tagId: string): void {
    const article = this.article();
    if (!article) return;

    this.api.unlinkTag(article.id, tagId).subscribe({
      next: () => this.load(article.id),
      error: () => this.error.set('Could not detach the tag.')
    });
  }
}
