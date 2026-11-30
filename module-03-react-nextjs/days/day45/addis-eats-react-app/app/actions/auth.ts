'use server';

import { createSession, destroySession } from '../lib/auth';
import { redirect } from 'next/navigation';

export async function signInAction(formData: FormData) {
    const email = formData.get('email') as string;
    const next = (formData.get('next') as string) || '/';

    if (email === 'chef@addiseats.com') {
        await createSession({
            userId: 'staff_1',
            name: 'Chef Almaz',
            email,
            role: 'staff'
        });
    } else {
        await createSession({
            userId: 'cust_1',
            name: 'Abebe Bikila',
            email: email || 'abebe@addiseats.com',
            role: 'customer'
        });
    }

    // Open-redirect protection check
    const safeDestination = next.startsWith('/') && !next.startsWith('//') ? next : '/';
    redirect(safeDestination);
}

export async function signOutAction() {
    await destroySession();
    redirect('/signin');
}