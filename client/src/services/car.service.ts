import api from './api';
import { Car, SearchCarsDto } from '../types';

export const carService = {
  async getAllCars(): Promise<Car[]> {
    const response = await api.get<Car[]>('/cars');
    return response.data;
  },

  async getCarById(id: string): Promise<Car> {
    const response = await api.get<Car>(`/cars/${id}`);
    return response.data;
  },

  async searchCars(searchDto: SearchCarsDto): Promise<Car[]> {
    const response = await api.post<Car[]>('/cars/search', searchDto);
    return response.data;
  },

  async checkAvailability(id: string, startDate: string, endDate: string): Promise<boolean> {
    const response = await api.get<{ isAvailable: boolean }>(
      `/cars/${id}/availability`,
      { params: { startDate, endDate } }
    );
    return response.data.isAvailable;
  }
};
