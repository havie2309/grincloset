import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { DonationService } from '../core/services/donation';
import { AuthService } from '../core/services/auth';
import { DEFAULT_DONATION_TIME_SLOTS } from '../models/donation';

@Component({
  selector: 'app-donate',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './donate.html',
  styleUrl: './donate.scss'
})
export class Donate implements OnInit {
  private static readonly slotLoadRetryCount = 3;
  private donationService = inject(DonationService);
  authService = inject(AuthService);

  readonly timeSlots = signal<string[]>([]);
  loadingSlots = true;
  submitting = false;
  loadError = '';
  submitError = '';
  successMessage = '';

  name = '';
  email = '';
  timeSlot = '';
  note = '';

  async ngOnInit(): Promise<void> {
    const user = this.authService.currentUser();
    if (user?.email) {
      this.email = user.email;
    }

    await this.loadTimeSlots();
  }

  async submit(): Promise<void> {
    this.submitError = '';
    this.successMessage = '';

    const n = this.name.trim();
    const e = this.email.trim();
    if (!n || !e || !this.timeSlot) {
      this.submitError = 'Please enter your name, email, and choose a time slot.';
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
      this.submitError =
        body?.message ||
        body?.details ||
        (typeof body === 'string' ? body : null) ||
        'Something went wrong. Please try again.';
    } finally {
      this.submitting = false;
    }
  }

  private async loadTimeSlots(): Promise<void> {
    this.loadingSlots = true;
    this.loadError = '';

    for (let attempt = 1; attempt <= Donate.slotLoadRetryCount; attempt++) {
      try {
        const res = await firstValueFrom(this.donationService.getTimeSlots());
        const slots = (res.slots ?? []).map(slot => slot.trim()).filter(Boolean);

        if (slots.length > 0) {
          this.timeSlots.set(slots);
          this.loadingSlots = false;
          return;
        }
      } catch {
        // Retry a couple of times first so temporary API cold starts do not break the page.
      }

      if (attempt < Donate.slotLoadRetryCount) {
        await this.delay(attempt * 1000);
      }
    }

    this.timeSlots.set([...DEFAULT_DONATION_TIME_SLOTS]);
    this.loadError = 'Live time slots could not be loaded, so the standard schedule is shown below.';
    this.loadingSlots = false;
  }

  private delay(ms: number): Promise<void> {
    return new Promise(resolve => setTimeout(resolve, ms));
  }
}
