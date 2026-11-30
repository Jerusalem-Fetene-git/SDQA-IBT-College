import { MetadataRoute } from 'next';
import { DISHES } from '@/lib/db';

export default function sitemap(): MetadataRoute.Sitemap {
    const baseUrl = 'https://addis-eats.vercel.app';

    // Only public indexable dish routes — private routes (/orders, /kitchen) are strictly excluded
    const dishUrls = DISHES.map(dish => ({
        url: `${baseUrl}/menu#${dish.id}`,
        lastModified: new Date(),
        changeFrequency: 'weekly' as const,
        priority: 0.8
    }));

    return [
        {
            url: baseUrl,
            lastModified: new Date(),
            changeFrequency: 'daily',
            priority: 1.0
        },
        {
            url: `${baseUrl}/menu`,
            lastModified: new Date(),
            changeFrequency: 'daily',
            priority: 0.9
        },
        ...dishUrls
    ];
}