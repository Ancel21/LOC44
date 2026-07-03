import { create } from 'zustand';
import { persist } from 'zustand/middleware';
import { jwtDecode } from 'jwt-decode';

interface AuthState {
  token: string | null;
  user: {
    email: string;
    firstName: string;
    lastName: string;
    role: string;
    userId: string;
  } | null;
  isAuthenticated: boolean;
  login: (token: string, userData: any) => void;
  logout: () => void;
  isAdmin: () => boolean;
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set, get) => ({
      token: null,
      user: null,
      isAuthenticated: false,
      login: (token: string, userData: any) => {
        localStorage.setItem('token', token);
        const decoded: any = jwtDecode(token);
        set({
          token,
          user: {
            ...userData,
            userId: decoded.nameid || decoded.sub
          },
          isAuthenticated: true,
        });
      },
      logout: () => {
        localStorage.removeItem('token');
        set({ token: null, user: null, isAuthenticated: false });
      },
      isAdmin: () => {
        const state = get();
        return state.user?.role === 'Admin';
      },
    }),
    {
      name: 'auth-storage',
    }
  )
);
