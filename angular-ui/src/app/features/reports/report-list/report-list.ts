import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';

import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTableModule } from '@angular/material/table';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { Report } from '../../../models/report.model';
import { ReportStatus } from '../../../models/enums';
import { ReportService } from '../../../core/services/report';
import { AuthService } from '../../../core/services/auth';
import { NavbarComponent } from '../../../shared/navbar/navbar';

@Component({
  selector: 'app-report-list',
  standalone: true,
  imports: [
    CommonModule, RouterModule,
    MatToolbarModule, MatButtonModule,
    MatIconModule, MatTableModule, MatSnackBarModule,
    NavbarComponent
  ],
  templateUrl: './report-list.html',
  styleUrl: './report-list.scss'
})
export class ReportListComponent implements OnInit {
  reports = signal<Report[]>([]);
  displayedColumns = ['index', 'reportDate', 'note', 'status', 'actions'];

  constructor(
    private reportService: ReportService,
    private authService: AuthService,
    private router: Router,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadReports();
  }

  loadReports(): void {
    const userId = this.authService.getCurrentUserId();
    this.reportService.getByCreatorId(userId).subscribe({
      next: (data) => {
        const list = Array.isArray(data) ? data : (data as any).items ?? [];
        this.reports.set(list);
      },
      error: () => this.snackBar.open('Failed to load reports.', 'Close', { duration: 3000 })
    });
  }

  statusLabel(status: number): string {
    switch (status) {
      case ReportStatus.IsDraft:     return 'Draft';
      case ReportStatus.IsApproved:  return 'Approved';
      case ReportStatus.IsSubmitted: return 'Submitted';
      default: return `Unknown (${status})`;
    }
  }

  statusClass(status: number): string {
    switch (status) {
      case ReportStatus.IsDraft:     return 'draft';
      case ReportStatus.IsApproved:  return 'approved';
      case ReportStatus.IsSubmitted: return 'submitted';
      default: return 'unknown';
    }
  }

  isSubmitted(report: Report): boolean {
  return report.status === ReportStatus.IsSubmitted 
      || report.status === ReportStatus.IsApproved;
}

  goToCreate():              void { this.router.navigate(['/reports/create']); }
  onEdit(report: Report):    void { this.router.navigate(['/reports/edit', report.id]); }
  onHandover(report: Report): void { this.router.navigate(['/handovers/send', report.id]); }

  onDelete(report: Report): void {
    if (!confirm(`Delete report #${report.id}?`)) return;
    this.reportService.delete(report.id!).subscribe({
      next:  () => { this.snackBar.open('Deleted.', 'Close', { duration: 3000 }); this.loadReports(); },
      error: () => this.snackBar.open('Failed to delete.', 'Close', { duration: 3000 })
    });
  }
}