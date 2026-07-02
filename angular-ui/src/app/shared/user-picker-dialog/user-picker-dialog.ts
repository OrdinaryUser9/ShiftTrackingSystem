import { Component, EventEmitter, Inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { User } from '../../models/user.model';

export interface UserPickerData {
  users: User[];
  addedBadgeCodes: string[];
}

@Component({
  selector: 'app-user-picker-dialog',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatDialogModule, MatButtonModule,
    MatFormFieldModule, MatInputModule,
    MatIconModule, MatTableModule
  ],
  templateUrl: './user-picker-dialog.html',
  styleUrl: './user-picker-dialog.scss'
})
export class UserPickerDialogComponent {
  @Output() userAdded = new EventEmitter<User>();

  search = '';
  columns = ['fullName', 'badgeCode', 'email', 'add'];

  constructor(
    public dialogRef: MatDialogRef<UserPickerDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public data: UserPickerData
  ) {}

  filteredUsers(): User[] {
    const q = this.search.toLowerCase().trim();
    if (!q) return this.data.users;
    return this.data.users.filter(u =>
      u.fullName.toLowerCase().includes(q)   ||
      u.badgeCode?.toLowerCase().includes(q) ||
      u.email.toLowerCase().includes(q)
    );
  }

  isAdded(u: User): boolean {
    return this.data.addedBadgeCodes.includes(u.badgeCode ?? '');
  }

  pick(u: User): void {
    this.userAdded.emit(u);  // ← emit instead of close
  }
}