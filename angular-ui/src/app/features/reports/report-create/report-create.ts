import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { User } from '../../../models/user.model';
import { VisitorType, ReportStatus } from '../../../models/enums';

import { ReportService } from '../../../core/services/report';
import { UserService } from '../../../core/services/user';
import { VisitorService } from '../../../core/services/visitor';
import { ShiftService } from '../../../core/services/shift';
import { AuthService } from '../../../core/services/auth';

import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { UserPickerDialogComponent } from '../../../shared/user-picker-dialog/user-picker-dialog';

export interface AttendeeEntry {
  fullName: string;
  documentName: string;  // badgeCode for employees, doc name for guests
  visitorType: VisitorType;
  isEmployee: boolean;
}

@Component({
  selector: 'app-report-create',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule,
    MatToolbarModule, MatButtonModule, MatFormFieldModule,
    MatInputModule, MatTableModule, MatIconModule,
    MatSelectModule, MatDividerModule, MatSnackBarModule,
    MatDialogModule
  ],
  templateUrl: './report-create.html',
  styleUrl: './report-create.scss'
})
export class ReportCreateComponent implements OnInit {
  form: FormGroup;
  guestForm: FormGroup;

  allUsers   = signal<User[]>([]);
  attendees  = signal<AttendeeEntry[]>([]);

  // userSearch  = '';
  saving      = false;
  detectedShiftId   = 0;
  detectedShiftName = '';

  userColumns     = ['fullName', 'badgeCode', 'email', 'add'];
  attendeeColumns = ['fullName', 'documentName', 'type', 'remove'];

  VisitorType = VisitorType;
  visitorTypeOptions = [
    { value: VisitorType.Contractor, label: 'Contractor' },
    { value: VisitorType.Visitor,    label: 'Visitor'    }
  ];

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private snackBar: MatSnackBar,
    private dialog: MatDialog, 
    private reportService: ReportService,
    private userService: UserService,
    private visitorService: VisitorService,
    private shiftService: ShiftService,
    private authService: AuthService
  ) {
    this.form = this.fb.group({
      note: ['', Validators.required]
    });

    this.guestForm = this.fb.group({
      fullName:     ['', Validators.required],
      documentName: ['', Validators.required],
      visitorType:  [VisitorType.Visitor, Validators.required]
    });
  }

  ngOnInit(): void {
    this.userService.getAll().subscribe({
      next: data => this.allUsers.set(data),
      error: () => this.snackBar.open('Failed to load users.', 'Close', { duration: 3000 })
    });

    this.shiftService.getAll().subscribe({
      next: shifts => {
        this.detectedShiftId   = this.shiftService.detectShiftId(shifts);
        this.detectedShiftName = shifts.find(s => s.id === this.detectedShiftId)?.name ?? 'Unknown';
      },
      error: () => this.snackBar.open('Failed to load shifts.', 'Close', { duration: 3000 })
    });
  }

  // filteredUsers(): User[] {
  //   const q = this.userSearch.toLowerCase().trim();
  //   if (!q) return this.allUsers();
  //   return this.allUsers().filter(u =>
  //     u.fullName.toLowerCase().includes(q)   ||
  //     u.badgeCode?.toLowerCase().includes(q) ||
  //     u.email.toLowerCase().includes(q)
  //   );
  // }

  isAdded(user: User): boolean {
    return this.attendees().some(a => a.isEmployee && a.documentName === user.badgeCode);
  }

  addEmployee(user: User): void {
    if (this.isAdded(user)) return;
    this.attendees.update(list => [...list, {
      fullName:     user.fullName,
      documentName: user.badgeCode ?? '',
      visitorType:  VisitorType.Employee,
      isEmployee:   true
    }]);
  }

  addGuest(): void {
    if (this.guestForm.invalid) return;
    this.attendees.update(list => [...list, {
      ...this.guestForm.value,
      isEmployee: false
    }]);
    this.guestForm.reset({ visitorType: VisitorType.Visitor });
  }

  openUserPicker(): void {
  const ref = this.dialog.open(UserPickerDialogComponent, {
    disableClose: true,
    data: {
      users: this.allUsers(),
      addedBadgeCodes: this.attendees()
        .filter(a => a.isEmployee)
        .map(a => a.documentName)
    }
  });

  ref.componentInstance.userAdded.subscribe((user: User) => {
    this.addEmployee(user);
    ref.componentInstance.data.addedBadgeCodes = this.attendees()
      .filter(a => a.isEmployee)
      .map(a => a.documentName);
  });
}

  removeAttendee(index: number): void {
    this.attendees.update(list => list.filter((_, i) => i !== index));
  }

  typeLabel(type: VisitorType): string {
    switch (type) {
      case VisitorType.Employee:   return 'Employee';
      case VisitorType.Contractor: return 'Contractor';
      case VisitorType.Visitor:    return 'Visitor';
    }
  }

  typeClass(type: VisitorType): string {
    switch (type) {
      case VisitorType.Employee:   return 'type-0';
      case VisitorType.Contractor: return 'type-1';
      case VisitorType.Visitor:    return 'type-2';
    }
  }

  onSave(): void {
    if (this.form.invalid) return;
    this.saving = true;

    const creatorId = this.authService.getCurrentUserId();
    const now = new Date().toISOString();

    this.reportService.create({
      note:       this.form.value.note,
      creatorId,
      shiftId:    this.detectedShiftId,
      status:     ReportStatus.IsDraft,
      reportDate: now
    }).subscribe({
      next: (createdReport: any) => {
        const reportId = createdReport.id;
        const saves = this.attendees().map(a =>
          this.visitorService.create({
            fullName:     a.fullName,
            documentName: a.documentName,
            visitorType:  a.visitorType,
            entryTime:    now,
            leaveTime:    now,
            reportId
          }).toPromise()
        );

        Promise.all(saves).then(() => {
          this.saving = false;
          this.snackBar.open('Report created.', 'Close', { duration: 3000 });
          this.router.navigate(['/reports']);
        }).catch(() => {
          this.saving = false;
          this.snackBar.open('Report saved but some attendees failed.', 'Close', { duration: 4000 });
          this.router.navigate(['/reports']);
        });
      },
      error: () => {
        this.saving = false;
        this.snackBar.open('Failed to create report.', 'Close', { duration: 3000 });
      }
    });
  }

  goBack(): void { this.router.navigate(['/reports']); }
}