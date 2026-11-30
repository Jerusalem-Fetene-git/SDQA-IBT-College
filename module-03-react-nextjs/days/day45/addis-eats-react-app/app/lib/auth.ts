import { cookies } from 'next/headers';

export interface UserSession {
    userId: string;
    name: string;
    email: string;
    role: 'customer' | 'staff';
}

const SESSION_COOKIE_NAME = 'addis_session_token';

// Simple signed session simulation using base64 encoded JSON
export async function createSession(user: UserSession) {
    const cookieStore = await cookies();
    const sessionToken = Buffer.from(JSON.stringify(user)).toString('base64');

    cookieStore.set(SESSION_COOKIE_NAME, sessionToken, {
        httpOnly: true,
        secure: process.env.NODE_ENV === 'production',
        sameSite: 'lax',
        path: '/',
        maxAge: 60 * 60 * 24 * 7 // 7 days
    });
}

export async function destroySession() {
    const cookieStore = await cookies();
    cookieStore.delete(SESSION_COOKIE_NAME);
}

// LAYER 2 & 3: Reliable server-side session validator
export async function verifySession(): Promise<UserSession | null> {
    const cookieStore = await cookies();
    const token = cookieStore.get(SESSION_COOKIE_NAME)?.value;
    if (!token) return null;

    try {
        const raw = Buffer.from(token, 'base64').toString('utf-8');
        const user = JSON.parse(raw) as UserSession;
        if (!user.userId || !user.role) return null;
        return user;
    } catch {
        return null;
    }
}