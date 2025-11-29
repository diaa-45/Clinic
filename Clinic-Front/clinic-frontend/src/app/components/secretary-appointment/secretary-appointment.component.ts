import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { PatientFormComponent } from '../patient-form/patient-form.component';
import { FreeSlotsComponent } from '../free-slots/free-slots.component';
import { AppointmentsGridComponent } from '../appointments-grid/appointments-grid.component';
import { DoctorService } from '../../services/doctor.service';
import { PatientService } from '../../services/patient.service';
import { AppointmentService } from '../../services/appointment.service';

@Component({
  selector: 'app-secretary-appointment',
  imports: [CommonModule, FormsModule, ReactiveFormsModule, PatientFormComponent, FreeSlotsComponent, AppointmentsGridComponent],
  templateUrl: './secretary-appointment.component.html',
  styleUrl: './secretary-appointment.component.css'
})

export class SecretaryAppointmentComponent implements OnInit {
  doctors: any[] = [];
  patients: any[] = [];
  appointments: any[] = [];

  selectedDoctorId: number | null = null;
  selectedDate: string | null = null; 
  selectedPatientId: number | null = null;

  slots: string[] = [];
  loadingSlots = false;
  pickedSlot: string | null = null;

  constructor(
    private docSrv: DoctorService,
    private patientSrv: PatientService,
    private apptSrv: AppointmentService
  ) {}

  ngOnInit() {
    this.loadDoctors();
    this.loadPatients();
    const today = new Date();
    this.selectedDate = today.toISOString().substring(0,10);
    this.loadAppointments();
  }

  loadDoctors() {
    this.docSrv.getAll().subscribe(d => this.doctors = d);
  }

  loadPatients() {
    this.patientSrv.getAll().subscribe(p => this.patients = p);
  }

  onPatientCreated(p: any) {
    this.patients.push(p);
    this.selectedPatientId = p.id;
  }

  onDoctorChange() {
    this.pickedSlot = null;
    this.slots = [];
    this.loadAppointments();
    this.tryLoadSlots();
  }

  onDateChange() {
    this.pickedSlot = null;
    this.slots = [];
    this.tryLoadSlots();
    this.loadAppointments();
  }

  tryLoadSlots() {
    if (!this.selectedDoctorId || !this.selectedDate) return;
    this.loadingSlots = true;
    this.apptSrv.getFreeSlots(this.selectedDoctorId, this.selectedDate).subscribe(s => {
      this.slots = s;
      this.loadingSlots = false;
    }, err => {
      console.error(err);
      alert('Failed to load slots');
      this.loadingSlots = false;
    });
  }

  onSlotSelected(s: string) {
    this.pickedSlot = s;
  }

  onConfirmSlot(s: string) {
    this.pickedSlot = s;
  }

  bookSelected() {
    if (!this.selectedPatientId || !this.selectedDoctorId || !this.selectedDate || !this.pickedSlot) {
      alert('اختر كل الحقول المطلوبة');
      return;
    }

    const dto = {
      patientId: Number(this.selectedPatientId),
      doctorId: Number(this.selectedDoctorId),
      appointmentDate: this.selectedDate,
      startTime: this.pickedSlot
    };

    this.apptSrv.create(dto).subscribe(res => {
      alert('Appointment created');
      this.loadAppointments();
      this.tryLoadSlots();
      this.pickedSlot = null;
    }, err => {
      console.error(err);
      alert(err?.error?.message || 'Failed to create appointment');
      this.tryLoadSlots();
    });
  }

  loadAppointments() {
    if (!this.selectedDoctorId || !this.selectedDate) {
      const date = this.selectedDate ?? new Date().toISOString().substring(0,10);
      this.apptSrv.getAll(undefined, date).subscribe(res => this.appointments = res);
      return;
    }
    this.apptSrv.getAll(this.selectedDoctorId, this.selectedDate).subscribe(res => this.appointments = res);
  }
}
