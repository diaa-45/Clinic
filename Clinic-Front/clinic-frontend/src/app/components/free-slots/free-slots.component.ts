import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-free-slots',
  imports: [CommonModule],
  templateUrl: './free-slots.component.html',
  styleUrl: './free-slots.component.css'
})
export class FreeSlotsComponent {
  @Input() slots: string[] = [];
  @Input() loading = false;
  @Output() slotSelected = new EventEmitter<string>();
  @Output() confirmSelected = new EventEmitter<string>();

  selected: string | null = null;

  select(s: string) {
    this.selected = s;
    this.slotSelected.emit(s);
  }

  confirm() {
    if (this.selected) this.confirmSelected.emit(this.selected);
  }
}
