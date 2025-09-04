import { Routes } from '@angular/router';
import { NuevaOrdenComponent } from './pages/nueva-orden/nueva-orden';

export const routes: Routes = [
  { path: 'nueva-orden', component: NuevaOrdenComponent },
  { path: '', redirectTo: 'nueva-orden', pathMatch: 'full' },
  { path: '**', redirectTo: 'nueva-orden' }
];
