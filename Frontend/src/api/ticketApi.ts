import axios from "axios";
import type { Ticket, CreateTicketRequest, UpdateTicketRequest } from "../types/ticket";
import type { TicketStatus } from "../types/ticket";

const API_BASE = "http://localhost:5212/api";

const api = axios.create({
  baseURL: API_BASE,
});

// Axios interceptor: automatically attach JWT token to every request
api.interceptors.request.use((config) => {
  const token = localStorage.getItem("auth_token");
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Axios interceptor: handle 401 responses globally (skip login endpoint)
api.interceptors.response.use(
  (response) => response,
  (error) => {
    const isLoginRequest = error.config?.url?.includes("/auth/login");
    if (error.response?.status === 401 && !isLoginRequest) {
      localStorage.removeItem("auth_token");
      localStorage.removeItem("auth_role");
      window.location.href = "/login";
    }
    return Promise.reject(error);
  }
);

export async function getTickets(status?: TicketStatus, search?: string): Promise<Ticket[]> {
  const params: Record<string, string> = {};
  if (status) params.status = status;
  if (search) params.search = search;
  const { data } = await api.get<Ticket[]>("/tickets", { params });
  return data;
}

export async function getTicketById(id: string): Promise<Ticket> {
  const { data } = await api.get<Ticket>(`/tickets/${id}`);
  return data;
}

export async function createTicket(request: CreateTicketRequest): Promise<Ticket> {
  const { data } = await api.post<Ticket>("/tickets", request);
  return data;
}

export async function createTicketWithImage(formData: FormData): Promise<Ticket> {
  const { data } = await api.post<Ticket>("/tickets/with-image", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return data;
}

export async function updateTicket(id: string, request: UpdateTicketRequest): Promise<Ticket> {
  const { data } = await api.put<Ticket>(`/tickets/${id}`, request);
  return data;
}

export async function loginUser(username: string, password: string): Promise<{ token: string; expiresAt: string; role: string }> {
  const { data } = await api.post<{ token: string; expiresAt: string; role: string }>("/auth/login", { username, password });
  return data;
}
