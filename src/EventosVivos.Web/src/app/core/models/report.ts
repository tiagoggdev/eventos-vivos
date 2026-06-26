export interface OccupancyReport {
  eventId: number;
  eventTitle: string;
  venueName: string;
  totalCapacity: number;
  totalSold: number;
  totalLost: number;
  totalAvailable: number;
  occupancyPercentage: number;
  totalRevenue: number;
  eventStatus: string;
}
