import api from './api';
import { Booking, CreateBookingDto } from '../types';

export const bookingService = {
  async createBooking(data: CreateBookingDto): Promise<Booking> {
    const response = await api.post<Booking>('/bookings', data);
    return response.data;
  },

  async getBookingById(id: string): Promise<Booking> {
    const response = await api.get<Booking>(`/bookings/${id}`);
    return response.data;
  },

  async getMyBookings(): Promise<Booking[]> {
    const response = await api.get<Booking[]>('/bookings/my-bookings');
    return response.data;
  },

  async getAllBookings(): Promise<Booking[]> {
    const response = await api.get<Booking[]>('/bookings');
    return response.data;
  },

  async getPendingBookings(): Promise<Booking[]> {
    const response = await api.get<Booking[]>('/bookings/pending');
    return response.data;
  },

  async confirmBooking(id: string, adminNotes?: string): Promise<Booking> {
    const response = await api.post<Booking>(`/bookings/${id}/confirm`, { adminNotes });
    return response.data;
  },

  async rejectBooking(id: string, rejectionReason: string): Promise<Booking> {
    const response = await api.post<Booking>(`/bookings/${id}/reject`, { rejectionReason });
    return response.data;
  },

  async markAsPaid(id: string, paymentReference: string): Promise<Booking> {
    const response = await api.post<Booking>(`/bookings/${id}/mark-paid`, { paymentReference });
    return response.data;
  },

  async cancelBooking(id: string): Promise<Booking> {
    const response = await api.post<Booking>(`/bookings/${id}/cancel`);
    return response.data;
  }
};
