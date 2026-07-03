export interface User {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  role: 'Customer' | 'Admin';
}

export interface AuthResponse {
  token: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  expiresAt: string;
}

export interface Car {
  id: string;
  brand: string;
  model: string;
  year: number;
  color: string;
  licensePlate: string;
  seats: number;
  transmission: string;
  fuelType: string;
  mileage: number;
  dailyRate: number;
  depositAmount: number;
  description: string;
  imageUrl?: string;
  features: string[];
  status: string;
  location: string;
}

export interface Booking {
  id: string;
  userId: string;
  userName: string;
  userEmail: string;
  userPhone: string;
  carId: string;
  carBrand: string;
  carModel: string;
  carLicensePlate: string;
  startDate: string;
  endDate: string;
  totalDays: number;
  dailyRate: number;
  totalAmount: number;
  depositAmount: number;
  status: string;
  paymentStatus: string;
  customerNotes?: string;
  adminNotes?: string;
  rejectionReason?: string;
  createdAt: string;
  confirmedAt?: string;
  paidAt?: string;
}

export interface RegisterDto {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber: string;
  address?: string;
  city?: string;
  postalCode?: string;
  country?: string;
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface CreateBookingDto {
  carId: string;
  startDate: string;
  endDate: string;
  customerNotes?: string;
}

export interface SearchCarsDto {
  startDate?: string;
  endDate?: string;
  brand?: string;
  transmission?: string;
  fuelType?: string;
  minSeats?: number;
  maxDailyRate?: number;
}
