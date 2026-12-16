export interface User {
  userId: number;
  name: string;
  email: string;
}

export interface UserDetailsSignUp {
  name: string;
  email: string;
  password: string;
}

export interface UserDetailsLogin {
  email: string;
  password: string;
}

export interface AuthResponse {
  bearerToken: string;
  user: User;
}

export interface AuthFormState {
  error: string | null;
}
