import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'

declare module 'jwt-decode' {
  export function jwtDecode<T = any>(token: string): T;
}
