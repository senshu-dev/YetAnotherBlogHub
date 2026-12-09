import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  template: `
    <section class="page-container">
      <div class="surface empty-state">
        <div class="display-5 mb-2">404</div>
        <h1 class="h4 mb-2">Page not found</h1>
        <p class="mb-4">The page you are looking for does not exist.</p>
        <a class="btn btn-primary" routerLink="/">Back to articles</a>
      </div>
    </section>
  `
})
export class NotFoundComponent {
}
