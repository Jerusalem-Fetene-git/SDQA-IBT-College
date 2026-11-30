import type { Metadata } from 'next';
import { Inter } from 'next/font/google';
import Navbar from './components/Navbar';
import '@/app/globals.css';
import { Suspense } from 'react';

const inter = Inter({ subsets: ['latin'], display: 'swap' });

export const metadataBase = new URL('https://addis-eats.vercel.app');

export const metadata: Metadata = {
    metadataBase,
    title: {
        default: 'Addis Eats | Authentic Ethiopian Food Delivery',
        template: '%s | Addis Eats'
    },
    description: 'Order authentic Ethiopian dishes like Doro Wat, Tibs, and Beyaynetu in Addis Ababa.',
    openGraph: {
        title: 'Addis Eats | Fresh Ethiopian Delicacies',
        description: 'Hot authentic Ethiopian meals delivered directly to your doorstep.',
        url: 'https://addis-eats.vercel.app',
        siteName: 'Addis Eats',
        images: [
            {
                url: '/og-image.jpg',
                width: 1200,
                height: 630,
                alt: 'Addis Eats Dish Spread'
            }
        ],
        locale: 'en_US',
        type: 'website'
    }
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
    return (
        <html lang="en">
            <body className={`${inter.className} bg-stone-50 text-stone-900 min-h-screen flex flex-col`}>
              <Suspense fallback={<nav className="h-16 bg-gray-100" />}>
                    <Navbar />
                </Suspense>
                <main className="flex-1 max-w-6xl w-full mx-auto px-4 py-8">

                {children}</main>
            </body>
        </html>
    );
}