import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { HomeComponent } from './pages/home/home.component';
import { ArticleComponent } from './pages/article/article.component';
import { CreateArticleComponent } from './pages/create-article/create-article.component';
import { SigninCallbackComponent } from './pages/signin-callback/signin-callback.component';
import { SignoutCallbackComponent } from './pages/signout-callback/signout-callback.component';
import { NotFoundComponent } from './pages/not-found/not-found.component';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  {
    path: 'my-articles',
    component: HomeComponent,
    canActivate: [authGuard],
    data: { mine: true }
  },
  {
    path: 'blog/create',
    component: CreateArticleComponent,
    canActivate: [authGuard]
  },
  { path: 'blog/:id', component: ArticleComponent },
  { path: 'signin-callback', component: SigninCallbackComponent },
  { path: 'signout-callback', component: SignoutCallbackComponent },
  { path: '**', component: NotFoundComponent }
];
