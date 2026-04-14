export const TicketStatus = {
  New: "New",
  InProgress: "InProgress",
  Resolved: "Resolved",
  Closed: "Closed",
} as const;

export type TicketStatus = (typeof TicketStatus)[keyof typeof TicketStatus];

export interface Ticket {
  id: string;
  fullName: string;
  email: string;
  description: string;
  summary: string | null;
  status: TicketStatus;
  resolution: string | null;
  imagePath: string | null;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTicketRequest {
  fullName: string;
  email: string;
  description: string;
}

export interface UpdateTicketRequest {
  status?: TicketStatus;
  resolution?: string;
}
