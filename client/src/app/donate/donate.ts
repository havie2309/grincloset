import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { DonationService } from '../core/services/donation';
import { AuthService } from '../core/services/auth';

@Component({
  selector: 'app-donate',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './donate.html',
  styleUrl: './donate.scss'
})
export class Donate implements OnInit {
  private donationService = inject(DonationService);
  authService = inject(AuthService);

  readonly timeSlots = signal<string[]>([]);
  loadingSlots = true;
  submitting = false;
  error = '';
  successMessage = '';

  name = '';
  email = '';
  timeSlot = '';
  note = '';

  async ngOnInit(): Promise<void> {
    try {
      const res = await firstValueFrom(this.donationService.getTimeSlots());
      this.timeSlots.set(res.slots ?? []);
    } catch {
      this.error = 'Could not load time slots. Please refresh the page.';
    } finally {
      this.loadingSlots = false;
    }

    const user = this.authService.currentUser();
    if (user?.email) {
      this.email = user.email;
    }
  }

  async submit(): Promise<void> {
    this.error = '';
    this.successMessage = '';

    const n = this.name.trim();
    const e = this.email.trim();
    if (!n || !e || !this.timeSlot) {
      this.error = 'Please enter your name, email, and choose a time slot.';
      return;
    }

    this.submitting = true;
    try {
      const res = await firstValueFrom(
        this.donationService.submitDropOff({
          name: n,
          email: e,
          timeSlot: this.timeSlot,
          note: this.note.trim() || null
        })
      );
      this.successMessage = res.message;
      this.timeSlot = '';
      this.note = '';
    } catch (err: any) {
      const body = err?.error;
      this.error =
        body?.message ||
        body?.details ||
        (typeof body === 'string' ? body : null) ||
        'Something went wrong. Please try again.';
    } finally {
      this.submitting = false;
    }
  }
}
