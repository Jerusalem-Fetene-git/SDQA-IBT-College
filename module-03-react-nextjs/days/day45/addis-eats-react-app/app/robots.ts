import { MetadataRoute } from 'next';

export default function robots(): MetadataRoute.Robots {
    return {
        rules: {
            userAgent: '*',
            allow: ['/', '/menu'],
            disallow: ['/orders/', '/kitchen/', '/api/']
        },
        sitemap: 'https://addis-eats.vercel.app/sitemap.xml'
    };
}