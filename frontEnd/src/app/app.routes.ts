import { Routes } from '@angular/router';
import { FormPage } from './form-page/form-page';
import { RegisterPage } from './register-page/register-page';
import { MoviePage } from './movie-page/movie-page';
import { AddingMoviePage } from './adding-movie-page/adding-movie-page';
import { OneMoviePage } from './one-movie-page/one-movie-page';
import { EditPage } from './edit-page/edit-page';
import { SessionPage } from './session-page/session-page';
import { authGuard } from './Guards/auth-guard-guard';
import { SuggestionsPage } from './suggestion-page/suggestion-page';
import { adminGuard } from './Guards/admin-guard';
import { UserPage } from './user-page/user-page';

export const routes: Routes = [
    {path:'', component:MoviePage},
    {path:'login', component:FormPage},
    {path:'register', component:RegisterPage},
    {path:'addMovie', component:AddingMoviePage, canActivate: [adminGuard]},
    {path:'movie/:id', component:OneMoviePage},
    {path: 'edit/:id', component:EditPage, canActivate: [adminGuard]},
    {path: 'sessions', component:SessionPage},
    {path: 'suggestions', component:SuggestionsPage, canActivate:[authGuard]},
    {path: 'cabinet', component:UserPage, canActivate:[authGuard]}
];
