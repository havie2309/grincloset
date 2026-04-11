export interface DonationTimeSlotsResponse {
  slots: string[];
}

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
