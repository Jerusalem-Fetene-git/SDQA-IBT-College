import React, { createContext, useContext, useState } from "react";
import { useNavigate, useLocation } from "react-router-dom";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null); // null or user object

  const login = (username) => setUser({ name: username });
  const logout = () => setUser(null);

  return (
    <AuthContext.Provider value={{ user, login, logout }}>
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
    // Simple inline sign-in modal/form simulation or redirection wrapper
    return <UnauthenticatedPrompt targetPath={location.pathname} />;
  }

  return children;
}

function UnauthenticatedPrompt({ targetPath }) {
  const { login } = useAuth();
  const [name, setName] = useState("");

  return (
    <div className="p-8 max-w-md mx-auto bg-white rounded-xl shadow-md mt-10">
      <h2 className="text-xl font-bold mb-4">Sign-in Required</h2>
      <p className="text-gray-600 mb-4">Please sign in to access checkout for {targetPath}</p>
      <input
        type="text"
        placeholder="Enter your name"
        value={name}
        onChange={(e) => setName(e.target.value)}
        className="border p-2 w-full rounded mb-4"
      />
      <button
        onClick={() => name && login(name)}
        className="bg-orange-600 text-white px-4 py-2 rounded w-full hover:bg-orange-700"
      >
        Sign In & Continue
      </button>
    </div>
  );
}