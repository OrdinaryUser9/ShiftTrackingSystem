import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { MatTabsModule } from '@angular/material/tabs';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatDividerModule } from '@angular/material/divider';

import { HandoverService } from '../../../core/services/handover';
import { UserService } from '../../../core/services/user';
import { AuthService } from '../../../core/services/auth';
import { NavbarComponent } from '../../../shared/navbar/navbar';
import { Handover } from '../../../models/handover.model';
import { User } from '../../../models/user.model';
import { HandoverStatus } from '../../../models/enums';

@Component({
  selector: 'app-handover-list',
  standalone: true,
  imports: [
    CommonModule, FormsModule,
    MatTabsModule, MatButtonModule, MatIconModule,
    MatFormFieldModule, MatInputModule,
    MatSnackBarModule, MatDividerModule,
    NavbarComponent
  ],
  templateUrl: './handover-list.html',
  styleUrl: './handover-list.scss'
})
export class HandoverListComponent implements OnInit {
  sent     = signal<Handover[]>([]);
  received = signal<Handover[]>([]);
  users    = signal<User[]>([]);

  HandoverStatus = HandoverStatus;
  currentUserId  = 0;

  acceptingId  = signal<number | null>(null);
  acceptorNote = '';

  constructor(
    private handoverService: HandoverService,
    private userService:     UserService,
    private authService:     AuthService,
    private router:          Router,
    private snackBar:        MatSnackBar
  ) {}

  ngOnInit(): void {
    this.currentUserId = this.authService.getCurrentUserId();
    this.userService.getAll().subscribe({ next: data => this.users.set(data) });
    this.loadSent();
    this.loadReceived();
  }

  loadSent(): void {
    this.handoverService.getSentByUser(this.currentUserId).subscribe({
      next:  data => this.sent.set(data),
      error: ()   => this.snackBar.open('Failed to load sent.', 'Close', { duration: 3000 })
    });
  }

  loadReceived(): void {
    this.handoverService.getReceivedByUser(this.currentUserId).subscribe({
      next:  data => this.received.set(data),
      error: ()   => this.snackBar.open('Failed to load received.', 'Close', { duration: 3000 })
    });
  }

  getUserName(id: number): string {
    return this.users().find(u => u.id === id)?.fullName ?? `User #${id}`;
  }

  statusLabel(status: HandoverStatus): string {
    switch (status) {
      case HandoverStatus.Pending:       return 'Pending';
      case HandoverStatus.Accepted:      return 'Accepted';
      case HandoverStatus.AutoCancelled: return 'Auto-Cancelled';
      default: return 'Unknown';
    }
  }

  statusClass(status: HandoverStatus): string {
    switch (status) {
      case HandoverStatus.Pending:       return 'pending';
      case HandoverStatus.Accepted:      return 'accepted';
      case HandoverStatus.AutoCancelled: return 'auto-cancelled';
      default: return 'unknown';
    }
  }

  startAccept(handover: Handover): void {
    this.acceptingId.set(handover.id!);
    this.acceptorNote = '';
  }

  cancelAccept(): void {
    this.acceptingId.set(null);
    this.acceptorNote = '';
  }

  confirmAccept(handover: Handover): void {
    if (!this.acceptorNote.trim()) {
      this.snackBar.open('Please enter your note before accepting.', 'Close', { duration: 3000 });
      return;
    }

    // Send only what UpdateHandoverDto expects
    this.handoverService.update({
      id:           handover.id!,
      acceptorNote: this.acceptorNote,
      status:       HandoverStatus.Accepted
    }).subscribe({
      next: () => {
        this.snackBar.open('Handover accepted.', 'Close', { duration: 3000 });
        this.acceptingId.set(null);
        this.acceptorNote = '';
        this.loadReceived();
      },
      error: () => this.snackBar.open('Failed to accept.', 'Close', { duration: 3000 })
    });
  }

  deleteHandover(handover: Handover): void {
    if (!confirm('Delete this handover?')) return;
    this.handoverService.delete(handover.id!).subscribe({
      next: () => {
        this.snackBar.open('Deleted.', 'Close', { duration: 2000 });
        this.loadSent();
        this.loadReceived();
      },
      error: () => this.snackBar.open('Failed to delete.', 'Close', { duration: 3000 })
    });
  }

  goToReport(reportId: number): void {
    this.router.navigate(['/reports/edit', reportId]);
  }

  newHandover(reportId: number): void {
    this.router.navigate(['/handovers/send', reportId]);
  }
}