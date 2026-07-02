import { Component, Inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';

import { Report } from '../../../../models/report.model';
import { ReportStatus, HandoverStatus, VisitorType } from '../../../../models/enums';

@Component({
  selector: 'app-report-detail-dialog',
  standalone: true,
  imports: [
    CommonModule, MatDialogModule,
    MatButtonModule, MatIconModule, MatDividerModule
  ],
  templateUrl: './report-detail-dialog.html',
  styleUrl:    './report-detail-dialog.scss'
})
export class ReportDetailDialogComponent {
  HandoverStatus = HandoverStatus;

  constructor(@Inject(MAT_DIALOG_DATA) public data: Report) {}

  statusLabel(status: number): string {
    switch (status) {
      case ReportStatus.IsDraft:     return 'Draft';
      case ReportStatus.IsApproved:  return 'Approved';
      case ReportStatus.IsSubmitted: return 'Submitted';
      default: return 'Unknown';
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

  visitorTypeLabel(type: VisitorType): string {
    switch (type) {
      case VisitorType.Employee:   return 'Employee';
      case VisitorType.Contractor: return 'Contractor';
      case VisitorType.Visitor:    return 'Visitor';
    }
  }
}