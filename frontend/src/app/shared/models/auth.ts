export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface RefreshRequest {
  refreshToken: string;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAtUtc: string;
  member: AuthMember;
}

export interface AuthMember {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  isAdmin: boolean;
}
