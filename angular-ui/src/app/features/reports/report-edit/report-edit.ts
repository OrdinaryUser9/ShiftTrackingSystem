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
import { ReportStatus } from '../../../models/enums';

import { User } from '../../../models/user.model';
import { VisitorType} from '../../../models/enums';

import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { UserPickerDialogComponent } from '../../../shared/user-picker-dialog/user-picker-dialog';

export interface AttendeeRow {
  id?: number;           // undefined = not yet in DB
  fullName: string;
  documentName: string;
  visitorType: VisitorType;
  isEmployee: boolean;
  pendingDelete?: boolean; // staged for deletion
}

@Component({
  selector: 'app-report-edit',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule, RouterModule,
    MatToolbarModule, MatButtonModule, MatFormFieldModule,
    MatInputModule, MatIconModule, MatTableModule,
    MatSelectModule, MatDividerModule, MatSnackBarModule,
    MatDialogModule,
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

  reportStatus = signal<number>(0);
  ReportStatus = ReportStatus;

  // userSearch = '';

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
    private dialog:         MatDialog, 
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
      this.reportId = Number(this.route.snapshot.paramMap.get('id')); // ← was missing

      this.reportService.getById(this.reportId).subscribe({
        next: r => {
          this.reportStatus.set(r.status);
          this.noteForm.patchValue({ note: r.note });

          if (r.status === ReportStatus.IsSubmitted 
              || r.status === ReportStatus.IsApproved
              || r.status === ReportStatus.AutoSubmitted) {
            this.noteForm.disable();
            this.guestForm.disable();
          }

          this.attendees.set(
            (r.visitors ?? []).map(v => ({
              id:           v.id,
              fullName:     v.fullName,
              documentName: v.documentName,
              visitorType:  v.visitorType,
              isEmployee:   v.visitorType === VisitorType.Employee
            }))
          );
        },
        error: () => this.snackBar.open('Failed to load report.', 'Close', { duration: 3000 })
      });

      this.userService.getAll().subscribe({ // ← was also missing
        next: data => this.allUsers.set(data)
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

  // An employee counts as "added" if they're in the list and NOT staged for deletion
  isAdded(user: User): boolean {
    return this.attendees().some(
      a => a.isEmployee && a.documentName === user.badgeCode && !a.pendingDelete
    );
  }

  // Stage employee — no API call yet
  addEmployee(user: User): void {
    if (this.isAdded(user)) return;
    this.attendees.update(list => [...list, {
      fullName:     user.fullName,
      documentName: user.badgeCode ?? '',
      visitorType:  VisitorType.Employee,
      isEmployee:   true
      // id is undefined — will be created on Save
    }]);
  }

  openUserPicker(): void {
    const ref = this.dialog.open(UserPickerDialogComponent, {
      disableClose: true,
      data: {
        users: this.allUsers(),
        addedBadgeCodes: this.visibleAttendees()
          .filter(a => a.isEmployee)
          .map(a => a.documentName)
      }
    });

    ref.componentInstance.userAdded.subscribe((user: User) => {
      this.addEmployee(user);
      // update the dialog's added list in real time
      ref.componentInstance.data.addedBadgeCodes = this.visibleAttendees()
        .filter(a => a.isEmployee)
        .map(a => a.documentName);
    });
  }

  // Stage guest — no API call yet
  addGuest(): void {
    if (this.guestForm.invalid) return;
    const val = this.guestForm.value;
    this.attendees.update(list => [...list, {
      fullName:     val.fullName,
      documentName: val.documentName,
      visitorType:  val.visitorType,
      isEmployee:   false
    }]);
    this.guestForm.reset({ visitorType: VisitorType.Visitor });
  }

  // Stage removal — just mark or remove from list, no API call yet
  removeAttendee(index: number): void {
    this.attendees.update(list => {
      const row = list[index];
      if (row.id) {
        // Existing in DB — mark for deletion
        return list.map((a, i) =>
          i === index ? { ...a, pendingDelete: true } : a
        );
      } else {
        // Not yet in DB — just remove from staging list
        return list.filter((_, i) => i !== index);
      }
    });
  }

  // Visible attendees (hide pending-delete rows from the table)
  visibleAttendees(): AttendeeRow[] {
    return this.attendees().filter(a => !a.pendingDelete);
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

  // Save everything at once
  async onSaveChanges(): Promise<void> {
    if (this.noteForm.invalid) return;
    this.saving = true;
    const now = new Date().toISOString();

    try {
      // 1. Save note
      await this.reportService.update({
        id:     this.reportId,
        note:   this.noteForm.value.note,
        status: 0
      }).toPromise();

      // 2. Delete staged removals
      const toDelete = this.attendees().filter(a => a.pendingDelete && a.id);
      for (const a of toDelete) {
        await this.visitorService.delete(a.id!).toPromise();
      }

      // 3. Create new attendees (no id = not yet in DB)
      const toCreate = this.attendees().filter(a => !a.id && !a.pendingDelete);
      for (const a of toCreate) {
        await this.visitorService.create({
          fullName:     a.fullName,
          documentName: a.documentName,
          visitorType:  a.visitorType,
          entryTime:    now,
          leaveTime:    now,
          reportId:     this.reportId
        }).toPromise();
      }

      this.snackBar.open('Changes saved.', 'Close', { duration: 3000 });
      // Reload to get fresh state from DB
      this.router.navigate(['/reports/edit', this.reportId]);

    } catch {
      this.snackBar.open('Failed to save changes.', 'Close', { duration: 3000 });
    } finally {
      this.saving = false;
    }
  }

  get isSubmitted(): boolean {
    return this.reportStatus() === ReportStatus.IsSubmitted
        || this.reportStatus() === ReportStatus.IsApproved
        || this.reportStatus() === ReportStatus.AutoSubmitted;
  }

  goBack(): void { this.router.navigate(['/reports']); }
}