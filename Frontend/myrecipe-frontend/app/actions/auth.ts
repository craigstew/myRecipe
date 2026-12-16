'use server';

import { redirect } from 'next/navigation';
import { setSession, deleteSession } from '@/app/lib/session';

import type {
  UserDetailsSignUp,
  UserDetailsLogin,
  AuthFormState,
} from '@/app/types/auth';

const baseUrl = process.env.API_BASE_URL;

export async function signUp(
  previousState: AuthFormState,
  formData: FormData,
): Promise<AuthFormState> {
  const userDetails: UserDetailsSignUp = {
    name: String(formData.get('name') ?? '').trim(),
    email: String(formData.get('email') ?? '').trim(),
    password: String(formData.get('password') ?? ''),
  };

  const confirmPassword = formData.get('confirmPassword');

  if (!userDetails.name || !userDetails.email || !userDetails.password) {
    return { error: 'Please fill in all fields.' };
  }

  if (userDetails.password !== confirmPassword) {
    return { error: 'Passwords do not match.' };
  }

  try {
    const response = await fetch(`${baseUrl}/api/auth/signup`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(userDetails),
    });

    if (!response.ok) {
      return { error: 'Unable to create your account.' };
    }
  } catch {
    return { error: 'Unable to connect to the server.' };
  }

  redirect('/login');
}

export async function signIn(
  previousState: AuthFormState,
  formData: FormData,
): Promise<AuthFormState> {
  const userDetails: UserDetailsLogin = {
    email: String(formData.get('email') ?? '').trim(),
    password: String(formData.get('password') ?? ''),
  };

  if (!userDetails.email || !userDetails.password) {
    return { error: 'Please enter your email and password.' };
  }

  try {
    const response = await fetch(`${baseUrl}/api/auth/login`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(userDetails),
    });

    if (!response.ok) {
      return { error: 'Unable to log in. Check your details.' };
    }

    const data = await response.json();

    if (typeof data?.token !== 'string' || !data.token) {
      return { error: 'Invalid authentication response.' };
    }

    await setSession(data.token);
  } catch {
    return { error: 'Unable to connect to the server.' };
  }

  redirect('/');
}

export async function signOut() {
  await deleteSession();

  redirect('/login');
}
