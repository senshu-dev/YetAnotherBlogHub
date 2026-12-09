import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api/api.service';

@Component({
  selector: 'app-create-article',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './create-article.component.html',
  styleUrl: './create-article.component.css'
})
export class CreateArticleComponent {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder);

  readonly submitting = signal(false);
  readonly error = signal<string | null>(null);

  readonly form = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(100)]],
    details: ['', [Validators.maxLength(5000)]]
  });

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.submitting.set(true);
    this.error.set(null);

    this.api.createArticle({
      title: value.title.trim(),
      details: value.details.trim() || null
    }).subscribe({
      next: (id) => void this.router.navigate(['/blog', id]),
      error: () => {
        this.error.set('Could not create the article.');
        this.submitting.set(false);
      }
    });
  }
}
