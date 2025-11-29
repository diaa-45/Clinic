import { CommonModule } from '@angular/common';
import { Component, Input, OnChanges } from '@angular/core';

@Component({
  selector: 'app-appointments-grid',
  imports: [CommonModule],
  templateUrl: './appointments-grid.component.html',
  styleUrl: './appointments-grid.component.css'
})
export class AppointmentsGridComponent implements OnChanges {
  @Input() appointments: any[] = [];

  ngOnChanges() {}
}
