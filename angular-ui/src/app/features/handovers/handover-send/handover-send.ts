import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { HandoverService } from '../../../core/services/handover';
import { ReportService } from '../../../core/services/report';
import { UserService } from '../../../core/services/user';
import { AuthService } from '../../../core/services/auth';
import { NavbarComponent } from '../../../shared/navbar/navbar';

import { Report } from '../../../models/report.model';
import { User } from '../../../models/user.model';
import { HandoverStatus, ReportStatus, VisitorType } from '../../../models/enums';

@Component({
  selector: 'app-handover-send',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, FormsModule,
    MatButtonModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatIconModule, MatDividerModule,
    MatSnackBarModule, MatProgressSpinnerModule,
    NavbarComponent
  ],
  templateUrl: './handover-send.html',
  styleUrl:    './handover-send.scss'
})
export class HandoverSendComponent implements OnInit {
  form!: FormGroup;

  report   = signal<Report | null>(null);
  users    = signal<User[]>([]);
  loading  = signal(true);
  sending  = false;
  userSearch = '';

  reportId!: number;
  ReportStatus = ReportStatus;

  constructor(
    private fb:             FormBuilder,
    private route:          ActivatedRoute,
    private router:         Router,
    private snackBar:       MatSnackBar,
    private handoverService: HandoverService,
    private reportService:  ReportService,
    private userService:    UserService,
    private authService:    AuthService
  ) {}

  ngOnInit(): void {
    this.reportId = Number(this.route.snapshot.paramMap.get('reportId'));

    this.form = this.fb.group({
      acceptorId: [null, Validators.required],
      senderNote: ['',   Validators.required]
    });

    this.reportService.getById(this.reportId).subscribe({
      next:  r  => { this.report.set(r); this.loading.set(false); },
      error: () => {
        this.loading.set(false);
        this.snackBar.open('Failed to load report.', 'Close', { duration: 3000 });
      }
    });

    this.userService.getAll().subscribe({
      next: data => this.users.set(data)
    });
  }

  filteredUsers(): User[] {
    const q = this.userSearch.toLowerCase().trim();
    const me = this.authService.getCurrentUserId();
    const base = this.users().filter(u => u.id !== me);
    if (!q) return base;
    return base.filter(u =>
      u.fullName.toLowerCase().includes(q) ||
      u.email.toLowerCase().includes(q)
    );
  }

  statusLabel(status: ReportStatus): string {
    switch (status) {
      case ReportStatus.IsDraft:     return 'Draft';
      case ReportStatus.IsApproved:  return 'Approved';
      case ReportStatus.IsSubmitted: return 'Submitted';
      default: return 'Unknown';
    }
  }

  visitorTypeLabel(type: VisitorType): string {
    switch (type) {
      case VisitorType.Employee:   return 'Employee';
      case VisitorType.Contractor: return 'Contractor';
      case VisitorType.Visitor:    return 'Visitor';
      default:                     return 'Unknown';
    }
  }

  typeClass(type: VisitorType): string {
    switch (type) {
      case VisitorType.Employee:   return 'type-0';
      case VisitorType.Contractor: return 'type-1';
      case VisitorType.Visitor:    return 'type-2';
      default:                     return 'type-0';
    }
  }

  send(): void {
    if (this.form.invalid) return;
    this.sending = true;

    this.handoverService.create({
      reportId:     this.reportId,
      senderId:     this.authService.getCurrentUserId(),
      senderNote:   this.form.value.senderNote,
      acceptorId:   this.form.value.acceptorId,
      acceptorNote: '',
      status:       HandoverStatus.Pending
    }).subscribe({
      next: () => {
        this.sending = false;
        this.snackBar.open('Report handed over successfully!', 'Close', { duration: 3000 });
        this.router.navigate(['/handovers']);
      },
      error: () => {
        this.sending = false;
        this.snackBar.open('Failed to send handover.', 'Close', { duration: 3000 });
      }
    });
  }

  goBack(): void { this.router.navigate(['/reports']); }
}