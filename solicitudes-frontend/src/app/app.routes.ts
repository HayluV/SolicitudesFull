import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { InicioComponent } from './pages/inicio/inicio.component';
import { AuthGuard } from './core/guards/auth.guard';
import { EliminadasComponent } from './pages/eliminadas/eliminadas.component';
import { PublicGuard } from './core/guards/public.guard';
import { RegistroComponent } from './pages/registro/registro.component';
export const routes: Routes = [
    {
        path: 'login',
        component: LoginComponent,
        canActivate: [PublicGuard] 
    },
    {
        path: 'registro',
        component: RegistroComponent,
        canActivate: [PublicGuard] 
    },
    {
        path: 'inicio',
        component: InicioComponent,
        canActivate: [AuthGuard] 
    },
    {
        path:'eliminadas',
        component:EliminadasComponent,
        canActivate:[AuthGuard]
    },
    {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
    },
    {
        path: '**',
        redirectTo: 'login'
    }
];
