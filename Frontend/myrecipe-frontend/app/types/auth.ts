export interface User {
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
  token: string;
}

export interface AuthFormState {
  error: string | null;
}
