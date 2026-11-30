import { create } from "zustand";
import { persist } from "zustand/middleware";

export const useAuthStore = create(
    persist(
        (set, get) => ({
            user: null, // Currently logged in user
            usersList: [], // Registered accounts database simulation

            signup: (userData) => {
                const existing = get().usersList.find((u) => u.phone === userData.phone);
                if (existing) {
                    throw new Error("An account with this phone number already exists.");
                }
                const newUser = { name: userData.name, phone: userData.phone, pin: userData.pin };
                set((state) => ({
                    usersList: [...state.usersList, newUser],
                    user: { name: newUser.name, phone: newUser.phone }, // Automatically sign in
                }));
            },

            login: (credentials) => {
                const found = get().usersList.find(
                    (u) => u.phone === credentials.phone && u.pin === credentials.pin
                );
                if (!found) {
                    throw new Error("Invalid phone number or PIN. Please try again or sign up.");
                }
                set({ user: { name: found.name, phone: found.phone } });
            },

            logout: () => set({ user: null }),
        }),
        { name: "addis-eats-auth-system" }
    )
);