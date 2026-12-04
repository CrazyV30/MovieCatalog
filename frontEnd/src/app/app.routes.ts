import { Routes } from '@angular/router';
import { FormPage } from './form-page/form-page';
import { RegisterPage } from './register-page/register-page';
import { MoviePage } from './movie-page/movie-page';
import { AddingMoviePage } from './adding-movie-page/adding-movie-page';
import { OneMoviePage } from './one-movie-page/one-movie-page';
import { EditPage } from './edit-page/edit-page';
import { SessionPage } from './session-page/session-page';
import { authGuard } from './Guards/auth-guard-guard';

export const routes: Routes = [
    {path:'', component:MoviePage},
    {path:'login', component:FormPage},
    {path:'register', component:RegisterPage},
    {path:'addMovie', component:AddingMoviePage, canActivate: [authGuard]},
    {path:'movie/:id', component:OneMoviePage},
    {path: 'edit/:id', component:EditPage, canActivate: [authGuard]},
    {path: 'sessions', component:SessionPage}
];
