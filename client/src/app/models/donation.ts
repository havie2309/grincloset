export interface DonationTimeSlotsResponse {
  slots: string[];
}

export const DEFAULT_DONATION_TIME_SLOTS: string[] = [
  'Monday, 10:00 AM – 12:00 PM',
  'Monday, 2:00 PM – 4:00 PM',
  'Wednesday, 10:00 AM – 12:00 PM',
  'Wednesday, 2:00 PM – 4:00 PM',
  'Friday, 10:00 AM – 12:00 PM'
];

export interface CreateDonationDropOffDto {
  name: string;
  email: string;
  timeSlot: string;
  note: string | null;
}

export interface DonationDropOffCreatedDto {
  id: number;
  message: string;
}
