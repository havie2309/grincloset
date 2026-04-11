import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateDonationDropOffDto,
  DonationDropOffCreatedDto,
  DonationTimeSlotsResponse
} from '../../models/donation';

@Injectable({ providedIn: 'root' })
export class DonationService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiUrl + 'donations';

  getTimeSlots(): Observable<DonationTimeSlotsResponse> {
    return this.http.get<DonationTimeSlotsResponse>(`${this.baseUrl}/time-slots`);
  }

  submitDropOff(dto: CreateDonationDropOffDto): Observable<DonationDropOffCreatedDto> {
    return this.http.post<DonationDropOffCreatedDto>(`${this.baseUrl}/drop-off`, dto);
  }
}
