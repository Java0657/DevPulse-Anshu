import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { AdminLayoutComponent } from './admin/layout/admin-layout.component';
import { AdminLoginComponent } from './admin/pages/login/admin-login.component';
import { AdminDashboardComponent } from './admin/pages/dashboard/admin-dashboard.component';
import { AdminProjectsComponent } from './admin/pages/projects/admin-projects.component';
import { AdminSkillsComponent } from './admin/pages/skills/admin-skills.component';
import { AdminExperienceComponent } from './admin/pages/experience/admin-experience.component';
import { AdminContactComponent } from './admin/pages/contact/admin-contact.component';
import { adminAuthGuard, adminGuestGuard } from './core/guards/admin-auth.guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  {
    path: 'admin/login',
    component: AdminLoginComponent,
    canActivate: [adminGuestGuard]
  },
  {
    path: 'admin',
    component: AdminLayoutComponent,
    canActivate: [adminAuthGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: AdminDashboardComponent },
      { path: 'projects', component: AdminProjectsComponent },
      { path: 'skills', component: AdminSkillsComponent },
      { path: 'experience', component: AdminExperienceComponent },
      { path: 'contact', component: AdminContactComponent }
    ]
  },
  { path: '**', redirectTo: '' }
];
