'use client';

import { useTransition } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';

export default function DebouncedSearch() {
    const router = useRouter();
    const searchParams = useSearchParams();
    const [, startTransition] = useTransition();

    let timer: NodeJS.Timeout;

    const handleSearch = (term: string) => {
        clearTimeout(timer);
        timer = setTimeout(() => {
            const params = new URLSearchParams(searchParams);
            if (term.trim()) {
                params.set('q', term);
            } else {
                params.delete('q');
            }
            startTransition(() => {
                router.replace(`/menu?${params.toString()}`);
            });
        }, 300); // 300ms debounce
    };

    return (
        <div className="relative w-full max-w-md my-4">
            <input
                type="text"
                placeholder="Search Tibs, Doro Wat, Vegetarian..."
                defaultValue={searchParams.get('q') || ''}
                onChange={(e) => handleSearch(e.target.value)}
                className="w-full px-4 py-2 border border-stone-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-amber-600"
            />
        </div>
    );
}