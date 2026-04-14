import { createSlice, createAsyncThunk } from "@reduxjs/toolkit";
import type { Ticket, CreateTicketRequest, UpdateTicketRequest } from "../types/ticket";
import type { TicketStatus } from "../types/ticket";
import * as api from "../api/ticketApi";

interface TicketState {
  tickets: Ticket[];
  currentTicket: Ticket | null;
  loading: boolean;
  error: string | null;
}

const initialState: TicketState = {
  tickets: [],
  currentTicket: null,
  loading: false,
  error: null,
};

export const fetchTickets = createAsyncThunk(
  "tickets/fetchAll",
  async ({ status, search }: { status?: TicketStatus; search?: string }) => {
    return await api.getTickets(status, search);
  }
);

export const fetchTicketById = createAsyncThunk(
  "tickets/fetchById",
  async (id: string) => {
    return await api.getTicketById(id);
  }
);

export const addTicket = createAsyncThunk(
  "tickets/create",
  async (request: CreateTicketRequest) => {
    return await api.createTicket(request);
  }
);

export const addTicketWithImage = createAsyncThunk(
  "tickets/createWithImage",
  async (formData: FormData) => {
    return await api.createTicketWithImage(formData);
  }
);

export const editTicket = createAsyncThunk(
  "tickets/update",
  async ({ id, request }: { id: string; request: UpdateTicketRequest }) => {
    return await api.updateTicket(id, request);
  }
);

const ticketSlice = createSlice({
  name: "tickets",
  initialState,
  reducers: {
    clearCurrentTicket: (state) => {
      state.currentTicket = null;
    },
    clearError: (state) => {
      state.error = null;
    },
  },
  extraReducers: (builder) => {
    builder
      // Fetch all
      .addCase(fetchTickets.pending, (state) => {
        state.loading = true;
        state.error = null;
      })
      .addCase(fetchTickets.fulfilled, (state, action) => {
        state.loading = false;
        state.tickets = action.payload;
      })
      .addCase(fetchTickets.rejected, (state, action) => {
        state.loading = false;
        state.error = action.error.message ?? "Failed to fetch tickets";
      })
      // Fetch by ID
      .addCase(fetchTicketById.pending, (state) => {
        state.loading = true;
        state.error = null;
      })
      .addCase(fetchTicketById.fulfilled, (state, action) => {
        state.loading = false;
        state.currentTicket = action.payload;
      })
      .addCase(fetchTicketById.rejected, (state, action) => {
        state.loading = false;
        state.error = action.error.message ?? "Failed to fetch ticket";
      })
      // Create
      .addCase(addTicket.fulfilled, (state, action) => {
        state.tickets.unshift(action.payload);
      })
      .addCase(addTicketWithImage.fulfilled, (state, action) => {
        state.tickets.unshift(action.payload);
      })
      // Update
      .addCase(editTicket.fulfilled, (state, action) => {
        state.currentTicket = action.payload;
        const index = state.tickets.findIndex((t) => t.id === action.payload.id);
        if (index !== -1) state.tickets[index] = action.payload;
      });
  },
});

export const { clearCurrentTicket, clearError } = ticketSlice.actions;
export default ticketSlice.reducer;
