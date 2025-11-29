import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { PatientService } from '../../services/patient.service';

@Component({
  selector: 'app-patient-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './patient-form.component.html',
  styleUrl: './patient-form.component.css'
})
export class PatientFormComponent {
  @Output() createdPatient = new EventEmitter<any>();
  form! : FormGroup;
  ngOnInit(){
    this.form = this.fb.group({
      name: ['', Validators.required],
      birthDate: [null],
      phone: ['']
    });
  }

  created: any = null;

  constructor(private fb: FormBuilder, private patientSrv: PatientService) {}

  onSubmit() {
    if (this.form.invalid) return;
    const value = this.form.value;
    const dto = {
      name: value.name,
      birthDate: value.birthDate ? value.birthDate : null,
      phone: value.phone
    };
    this.patientSrv.create(dto).subscribe(res => {
      this.created = res;
      this.createdPatient.emit(res);
      this.form.reset();
    }, err => {
      console.error(err);
      alert('Failed to create patient');
    });
  }
}
