import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { ReportService } from '../../../core/services/report';
import { UserService } from '../../../core/services/user';
import { VisitorService } from '../../../core/services/visitor';
import { AuthService } from '../../../core/services/auth';
import { NavbarComponent } from '../../../shared/navbar/navbar';

import { User } from '../../../models/user.model';
import { VisitorType } from '../../../models/enums';

export interface AttendeeRow {
  id?: number;
  fullName: string;
  documentName: string;
  visitorType: VisitorType;
  isEmployee: boolean;
}

@Component({
  selector: 'app-report-edit',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule, RouterModule,
    MatToolbarModule, MatButtonModule, MatFormFieldModule,
    MatInputModule, MatIconModule, MatTableModule,
    MatSelectModule, MatDividerModule, MatSnackBarModule,
    NavbarComponent
  ],
  templateUrl: './report-edit.html',
  styleUrl: './report-edit.scss'
})
export class ReportEditComponent implements OnInit {
  noteForm:  FormGroup;
  guestForm: FormGroup;

  reportId!: number;
  saving = false;

  allUsers  = signal<User[]>([]);
  attendees = signal<AttendeeRow[]>([]);

  userSearch = '';

  userColumns     = ['fullName', 'badgeCode', 'email', 'add'];
  attendeeColumns = ['fullName', 'documentName', 'type', 'remove'];

  VisitorType = VisitorType;
  visitorTypeOptions = [
    { value: VisitorType.Contractor, label: 'Contractor' },
    { value: VisitorType.Visitor,    label: 'Visitor'    }
  ];

  constructor(
    private fb:             FormBuilder,
    private route:          ActivatedRoute,
    private router:         Router,
    private snackBar:       MatSnackBar,
    private reportService:  ReportService,
    private userService:    UserService,
    private visitorService: VisitorService,
    private authService:    AuthService
  ) {
    this.noteForm = this.fb.group({
      note: ['', Validators.required]
    });

    this.guestForm = this.fb.group({
      fullName:     ['', Validators.required],
      documentName: ['', Validators.required],
      visitorType:  [VisitorType.Visitor, Validators.required]
    });
  }

  ngOnInit(): void {
    this.reportId = Number(this.route.snapshot.paramMap.get('id'));

    this.reportService.getById(this.reportId).subscribe({
      next: r => {
        this.noteForm.patchValue({ note: r.note });
        const existing: AttendeeRow[] = (r.visitors ?? []).map(v => ({
          id:           v.id,
          fullName:     v.fullName,
          documentName: v.documentName,
          visitorType:  v.visitorType,
          isEmployee:   v.visitorType === VisitorType.Employee
        }));
        this.attendees.set(existing);
      },
      error: () => this.snackBar.open('Failed to load report.', 'Close', { duration: 3000 })
    });

    this.userService.getAll().subscribe({
      next: data => this.allUsers.set(data)
    });
  }

  filteredUsers(): User[] {
    const q = this.userSearch.toLowerCase().trim();
    if (!q) return this.allUsers();
    return this.allUsers().filter(u =>
      u.fullName.toLowerCase().includes(q)   ||
      u.badgeCode?.toLowerCase().includes(q) ||
      u.email.toLowerCase().includes(q)
    );
  }

  isAdded(user: User): boolean {
    return this.attendees().some(a => a.isEmployee && a.documentName === user.badgeCode);
  }

  addEmployee(user: User): void {
    if (this.isAdded(user)) return;
    const now = new Date().toISOString();
    this.visitorService.create({
      fullName:     user.fullName,
      documentName: user.badgeCode ?? '',
      visitorType:  VisitorType.Employee,
      entryTime:    now,
      leaveTime:    now,
      reportId:     this.reportId
    }).subscribe({
      next: (saved: any) => {
        this.attendees.update(list => [...list, {
          id:           saved.id,
          fullName:     user.fullName,
          documentName: user.badgeCode ?? '',
          visitorType:  VisitorType.Employee,
          isEmployee:   true
        }]);
        this.snackBar.open(`${user.fullName} added.`, 'Close', { duration: 2000 });
      },
      error: () => this.snackBar.open('Failed to add employee.', 'Close', { duration: 3000 })
    });
  }

  addGuest(): void {
    if (this.guestForm.invalid) return;
    const now = new Date().toISOString();
    const val = this.guestForm.value;
    this.visitorService.create({
      fullName:     val.fullName,
      documentName: val.documentName,
      visitorType:  val.visitorType,
      entryTime:    now,
      leaveTime:    now,
      reportId:     this.reportId
    }).subscribe({
      next: (saved: any) => {
        this.attendees.update(list => [...list, {
          id:           saved.id,
          fullName:     val.fullName,
          documentName: val.documentName,
          visitorType:  val.visitorType,
          isEmployee:   false
        }]);
        this.guestForm.reset({ visitorType: VisitorType.Visitor });
        this.snackBar.open('Guest added.', 'Close', { duration: 2000 });
      },
      error: () => this.snackBar.open('Failed to add guest.', 'Close', { duration: 3000 })
    });
  }

  removeAttendee(row: AttendeeRow, index: number): void {
    if (row.id) {
      this.visitorService.delete(row.id).subscribe({
        next:  () => {
          this.attendees.update(list => list.filter((_, i) => i !== index));
          this.snackBar.open('Removed.', 'Close', { duration: 2000 });
        },
        error: () => this.snackBar.open('Failed to remove.', 'Close', { duration: 3000 })
      });
    } else {
      this.attendees.update(list => list.filter((_, i) => i !== index));
    }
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

  onSaveReport(): void {
    if (this.noteForm.invalid) return;
    this.saving = true;
    this.reportService.update({
      id:     this.reportId,
      note:   this.noteForm.value.note,
      status: 0
    }).subscribe({
      next:  () => { this.saving = false; this.snackBar.open('Report saved.', 'Close', { duration: 3000 }); },
      error: () => { this.saving = false; this.snackBar.open('Failed to save.', 'Close', { duration: 3000 }); }
    });
  }

  goBack(): void { this.router.navigate(['/reports']); }
}