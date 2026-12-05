import { Component, EventEmitter, Input, Output } from '@angular/core'; // decorator

@Component({
  imports: [],
  selector: 'app-confirmation-dialog',
  styleUrl: './confirmation-dialog.component.css',
  templateUrl: './confirmation-dialog.component.html',
})
export class ConfirmationDialogComponent {
  @Input() title: string = ''; // not valuable because you use decorator
  @Input() body: string = '';

  @Output() confirm = new EventEmitter<boolean>(); // <> what will (send + receive) with EventEmitter

  confirmDelete(isConfirmed: boolean) {
    // emit() means run the EventEmitter<>();
    this.confirm.emit(isConfirmed);
  }
}
