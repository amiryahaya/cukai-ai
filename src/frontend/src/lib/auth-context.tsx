"use client";

import React, {
  createContext,
  useContext,
  useState,
  useEffect,
  useCallback,
  useMemo,
} from "react";
import type { User } from "./types";
import {
  login as apiLogin,
  register as apiRegister,
  getMe,
  logout as apiLogout,
  getAccessToken,
  refreshAccessToken,
  updateLanguage as apiUpdateLanguage,
} from "./api-client";

interface AuthContextValue {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  language: string;
  login: (email: string, password: string) => Promise<void>;
  register: (
    email: string,
    password: string,
    fullName?: string
  ) => Promise<void>;
  logout: () => void;
  setLanguage: (language: string) => void;
  refreshUser: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [language, setLanguageState] = useState("EN");

  const refreshUser = useCallback(async () => {
    try {
      const userData = await getMe();
      setUser(userData);
      if (userData.language) {
        setLanguageState(userData.language);
      }
    } catch {
      setUser(null);
    }
  }, []);

  useEffect(() => {
    const token = getAccessToken();
    if (token) {
      // Access token already in memory (e.g. just logged in)
      refreshUser().finally(() => setIsLoading(false));
    } else {
      // Page reload — access token lost from memory, try refresh via stored refresh token
      refreshAccessToken()
        .then((newToken) => {
          if (newToken) {
            return refreshUser();
          }
        })
        .finally(() => setIsLoading(false));
    }
  }, [refreshUser]);

  const login = useCallback(
    async (email: string, password: string) => {
      const response = await apiLogin(email, password);
      setUser(response.user);
      if (response.user.language) {
        setLanguageState(response.user.language);
      }
    },
    []
  );

  const register = useCallback(
    async (email: string, password: string, fullName?: string) => {
      const response = await apiRegister(email, password, fullName, language);
      setUser(response.user);
    },
    [language]
  );

  const logout = useCallback(() => {
    apiLogout().catch(() => {}); // Fire and forget server-side logout
    setUser(null);
  }, []);

  const setLanguage = useCallback(
    async (lang: string) => {
      setLanguageState(lang);
      if (user) {
        try {
          await apiUpdateLanguage(lang);
        } catch {
          // Silently fail — language is stored locally regardless
        }
      }
    },
    [user]
  );

  const value = useMemo<AuthContextValue>(
    () => ({
      user,
      isAuthenticated: !!user,
      isLoading,
      language,
      login,
      register,
      logout,
      setLanguage,
      refreshUser,
    }),
    [user, isLoading, language, login, register, logout, setLanguage, refreshUser]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (context === undefined) {
    throw new Error("useAuth must be used within an AuthProvider");
  }
  return context;
}
