import { createContext, useContext, useState, useCallback } from "react";
import type { ReactNode } from "react";

interface AuthState {
  token: string | null;
  role: string | null;
  isLoggedIn: boolean;
  isAdmin: boolean;
  login: (token: string, role: string) => void;
  logout: () => void;
}

const AuthContext = createContext<AuthState>({
  token: null,
  role: null,
  isLoggedIn: false,
  isAdmin: false,
  login: () => {},
  logout: () => {},
});

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem("auth_token"));
  const [role, setRole] = useState<string | null>(() => localStorage.getItem("auth_role"));

  const login = useCallback((newToken: string, newRole: string) => {
    localStorage.setItem("auth_token", newToken);
    localStorage.setItem("auth_role", newRole);
    setToken(newToken);
    setRole(newRole);
  }, []);

  const logout = useCallback(() => {
    localStorage.removeItem("auth_token");
    localStorage.removeItem("auth_role");
    setToken(null);
    setRole(null);
  }, []);

  return (
    <AuthContext.Provider value={{
      token,
      role,
      isLoggedIn: !!token,
      isAdmin: role === "Admin",
      login,
      logout,
    }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
