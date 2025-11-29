import { Routes } from '@angular/router';
import { SecretaryAppointmentComponent } from './components/secretary-appointment/secretary-appointment.component';

export const routes: Routes = [
    { path: '', component: SecretaryAppointmentComponent },
    { path: '**', redirectTo: '' }
];
