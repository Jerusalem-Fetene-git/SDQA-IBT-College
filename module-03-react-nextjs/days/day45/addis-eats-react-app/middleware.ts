import { NextResponse } from 'next/server';
import type { NextRequest } from 'next/server';

const PROTECTED_PREFIXES = ['/orders', '/kitchen'];

export function middleware(req: NextRequest) {
    const { pathname } = req.nextUrl;
    const sessionCookie = req.cookies.get('addis_session_token');

    const isProtected = PROTECTED_PREFIXES.some(prefix => pathname.startsWith(prefix));

    // Layer 1 Check: Verify presence of session cookie before routing
    if (isProtected && !sessionCookie) {
        const signInUrl = new URL('/signin', req.url);
        signInUrl.searchParams.set('next', pathname);
        return NextResponse.redirect(signInUrl);
    }

    return NextResponse.next();
}

export const config = {
    matcher: ['/orders/:path*', '/kitchen/:path*']
};