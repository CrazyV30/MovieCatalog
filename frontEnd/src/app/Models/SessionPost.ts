export interface SessionFormModel {
  Id?: number;
  MovieId: number | null;
  StartsAt: string;
  HallName: string;
  Price: number | null;
  AvailableSeats: number | null;
}