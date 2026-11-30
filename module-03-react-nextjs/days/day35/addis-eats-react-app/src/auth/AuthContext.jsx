import React, { createContext, useContext } from "react";
import { useAuthStore } from "./authStore";
import { useLocation, Navigate } from "react-router-dom";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
    const { user, logout } = useAuthStore();
    return (
        <AuthContext.Provider value={{ user, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    return useContext(AuthContext);
}

export function RequireAuth({ children }) {
    const { user } = useAuth();
    const location = useLocation();

    if (!user) {
        return <Navigate to="/login" state={{ from: location }} replace />;
    }

    return children;
}