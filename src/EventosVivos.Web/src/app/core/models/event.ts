export interface EventResponse {
  id: number;
  title: string;
  description: string;
  venueId: number;
  venueName: string;
  capacity: number;
  startDate: string;
  endDate: string;
  price: number;
  type: string;
  status: string;
  availableTickets: number;
  createdAt: string;
}

export interface CreateEventRequest {
  title: string;
  description: string;
  venueId: number;
  capacity: number;
  startDate: string;
  endDate: string;
  price: number;
  type: string;
}
