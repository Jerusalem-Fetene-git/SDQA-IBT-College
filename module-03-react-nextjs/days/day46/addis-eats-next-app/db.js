/**
 * Mock database and helper utilities for Addis Eats.
 * Provides data access functions for dishes, orders, server-side aggregations,
 * pagination, and sorting.
 */

// Mock dish records
const mockDishes = [
  {
    id: "dish_1",
    name: "Doro Wat",
    description: "Traditional spicy chicken stew served with injera and boiled egg.",
    price: 350,
    currency: "ETB",
    category: "Main",
    available: true,
  },
  {
    id: "dish_2",
    name: "Beyaynetu",
    description: "Assorted vegan fasting dishes served on injera.",
    price: 220,
    currency: "ETB",
    category: "Vegetarian",
    available: true,
  },
  {
    id: "dish_3",
    name: "Kitfo",
    description: "Minced beef seasoned with mitmita and niter kibbeh.",
    price: 400,
    currency: "ETB",
    category: "Main",
    available: true,
  },
  {
    id: "dish_4",
    name: "Shiro Tegabeno",
    description: "Rich chickpea flour stew served bubbling hot in a clay pot.",
    price: 180,
    currency: "ETB",
    category: "Vegetarian",
    available: true,
  },
];

// Authenticated session user
const mockSessionUser = {
  id: "user_addis_101",
  name: "Abebe Bikila",
  email: "abebe@example.com",
};

// Seed historical orders for June 2026 across Addis Ababa neighbourhoods
const mockOrders = [
  { id: "ORD-801", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 14200, date: "2026-06-01", status: "Delivered", items: 4 },
  { id: "ORD-802", userId: "user_addis_101", dishId: "dish_2", area: "Kazanchis", total: 6800, date: "2026-06-01", status: "Delivered", items: 2 },
  { id: "ORD-803", userId: "user_addis_101", dishId: "dish_3", area: "Megenagna", total: 9500, date: "2026-06-02", status: "Delivered", items: 3 },
  { id: "ORD-804", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 18400, date: "2026-06-02", status: "Delivered", items: 5 },
  { id: "ORD-805", userId: "user_addis_101", dishId: "dish_4", area: "Piassa", total: 5400, date: "2026-06-03", status: "Delivered", items: 2 },
  { id: "ORD-806", userId: "user_addis_101", dishId: "dish_3", area: "Kazanchis", total: 11200, date: "2026-06-03", status: "Delivered", items: 3 },
  { id: "ORD-807", userId: "user_addis_101", dishId: "dish_2", area: "Megenagna", total: 7800, date: "2026-06-04", status: "Delivered", items: 2 },
  { id: "ORD-808", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 22100, date: "2026-06-04", status: "Delivered", items: 6 },
  { id: "ORD-809", userId: "user_addis_101", dishId: "dish_4", area: "Piassa", total: 8900, date: "2026-06-05", status: "Delivered", items: 3 },
  { id: "ORD-810", userId: "user_addis_101", dishId: "dish_3", area: "Kazanchis", total: 14500, date: "2026-06-05", status: "Delivered", items: 4 },
  { id: "ORD-811", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 19800, date: "2026-06-06", status: "Delivered", items: 5 },
  { id: "ORD-812", userId: "user_addis_101", dishId: "dish_2", area: "Megenagna", total: 6200, date: "2026-06-06", status: "Delivered", items: 2 },
  { id: "ORD-813", userId: "user_addis_101", dishId: "dish_4", area: "Piassa", total: 9100, date: "2026-06-07", status: "Delivered", items: 3 },
  { id: "ORD-814", userId: "user_addis_101", dishId: "dish_3", area: "Kazanchis", total: 8300, date: "2026-06-07", status: "Delivered", items: 2 },
  { id: "ORD-815", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 16700, date: "2026-06-08", status: "Delivered", items: 4 },
  { id: "ORD-816", userId: "user_addis_101", dishId: "dish_2", area: "Megenagna", total: 10400, date: "2026-06-08", status: "Delivered", items: 3 },
  { id: "ORD-817", userId: "user_addis_101", dishId: "dish_4", area: "Piassa", total: 7200, date: "2026-06-09", status: "Delivered", items: 2 },
  { id: "ORD-818", userId: "user_addis_101", dishId: "dish_3", area: "Kazanchis", total: 13100, date: "2026-06-09", status: "Delivered", items: 4 },
  { id: "ORD-819", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 24500, date: "2026-06-10", status: "Delivered", items: 7 },
  { id: "ORD-820", userId: "user_addis_101", dishId: "dish_2", area: "Megenagna", total: 8800, date: "2026-06-10", status: "Delivered", items: 3 },
  { id: "ORD-821", userId: "user_addis_101", dishId: "dish_4", area: "Piassa", total: 6400, date: "2026-06-11", status: "Delivered", items: 2 },
  { id: "ORD-822", userId: "user_addis_101", dishId: "dish_1", area: "Bole", total: 17200, date: "2026-06-11", status: "Delivered", items: 5 },
];

export const db = {
  dish: {
    findMany: async () => [...mockDishes],
    findUnique: async ({ where }) => mockDishes.find((d) => d.id === where.id) || null,
  },
  order: {
    findMany: async () => [...mockOrders],
  },
};

export async function getSession() {
  return mockSessionUser;
}

export async function getDish(id) {
  return mockDishes.find((d) => d.id === id) || null;
}

export async function createOrder(data) {
  const dish = await getDish(data.dishId);
  const total = dish ? dish.price * (data.quantity || 1) : 350;

  const newOrder = {
    id: `ORD-${Math.floor(823 + Math.random() * 200)}`,
    userId: mockSessionUser.id,
    dishId: data.dishId || "dish_1",
    area: data.area || "Bole",
    total: total,
    date: new Date().toISOString().split("T")[0],
    status: "Delivered",
    items: data.quantity || 1,
    name: data.name,
    phone: data.phone,
    notes: data.notes || "",
  };

  mockOrders.unshift(newOrder);
  return newOrder;
}

/**
 * Fetch all raw orders (internal server use only)
 */
export async function getAllOrders() {
  await new Promise((r) => setTimeout(r, 200));
  return [...mockOrders];
}

/**
 * Server-side sorted and paged query with state simulation
 */
export async function getOrdersFor(userId, {
  skip = 0,
  take = 5,
  sort = "date",
  dir = "desc",
  simulateError = false,
  simulateEmpty = false,
} = {}) {
  await new Promise((r) => setTimeout(r, 300)); // Network delay for skeleton observation

  if (simulateError) {
    throw new Error("Unable to connect to the database. Failed to fetch orders.");
  }

  if (simulateEmpty) {
    return { rows: [], total: 0 };
  }

  const userOrders = mockOrders.filter((o) => o.userId === userId);

  // Server-side sorting
  const sorted = [...userOrders].sort((a, b) => {
    let aVal = a[sort];
    let bVal = b[sort];

    if (sort === "date") {
      aVal = new Date(aVal).getTime();
      bVal = new Date(bVal).getTime();
    }

    if (aVal < bVal) return dir === "asc" ? -1 : 1;
    if (aVal > bVal) return dir === "asc" ? 1 : -1;
    return 0;
  });

  const rows = sorted.slice(skip, skip + take);

  return {
    rows,
    total: userOrders.length,
  };
}