export interface Dish {
    id: string;
    name: string;
    description: string;
    price: number;
    category: 'Wot' | 'Tibs' | 'Vegetarian' | 'Beverages';
    image: string;
}

export interface Order {
    id: string;
    userId: string;
    customerName: string;
    items: { dishId: string; name: string; quantity: number; price: number }[];
    total: number;
    status: 'PREPARING' | 'ON_THE_WAY' | 'DELIVERED' | 'CANCELLED';
    createdAt: string;
}

export const DISHES: Dish[] = [
    {
        id: 'dish_1',
        name: 'Special Doro Wat',
        description: 'Slow-cooked chicken drumstick in rich berbere sauce with hard-boiled egg and fresh injera.',
        price: 380,
        category: 'Wot',
        image: 'https://images.unsplash.com/photo-1541544741938-0af808871cc0?w=1200&h=800&fit=crop'
    },
    {
        id: 'dish_2',
        name: 'Sizzling Beef Tibs',
        description: 'Tender prime beef strips sauteed with rosemary, red onions, garlic, and sliced jalapenos.',
        price: 420,
        category: 'Tibs',
        image: 'https://images.unsplash.com/photo-1544025162-d76694265947?w=1200&h=800&fit=crop'
    },
    {
        id: 'dish_3',
        name: 'Beyaynetu (Veggie Feast)',
        description: 'Platter of misir wot, kik alicha, gomen, shiro, and fosolia served over sourdough teff injera.',
        price: 290,
        category: 'Vegetarian',
        image: 'https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=1200&h=800&fit=crop'
    }
];

export const ORDERS: Order[] = [
    {
        id: 'ord_101',
        userId: 'cust_1',
        customerName: 'Abebe Bikila',
        items: [{ dishId: 'dish_1', name: 'Special Doro Wat', quantity: 2, price: 380 }],
        total: 760,
        status: 'PREPARING',
        createdAt: new Date().toISOString()
    },
    {
        id: 'ord_102',
        userId: 'cust_2',
        customerName: 'Sara Hagos',
        items: [{ dishId: 'dish_2', name: 'Sizzling Beef Tibs', quantity: 1, price: 420 }],
        total: 420,
        status: 'ON_THE_WAY',
        createdAt: new Date(Date.now() - 3600000).toISOString()
    }
];