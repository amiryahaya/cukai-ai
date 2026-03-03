"use client";

import { useEffect, useState, useRef } from "react";
import { useRouter } from "next/navigation";
import { useAuth } from "@/lib/auth-context";
import { t } from "@/lib/i18n";
import { askQuestion } from "@/lib/api-client";
import type { ChatResponse } from "@/lib/types";

interface Message {
  id: string;
  role: "user" | "assistant";
  content: string;
  response?: ChatResponse;
}

export default function ChatPage() {
  const { isAuthenticated, isLoading, language } = useAuth();
  const router = useRouter();
  const [messages, setMessages] = useState<Message[]>([]);
  const [input, setInput] = useState("");
  const [sending, setSending] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    if (!isLoading && !isAuthenticated) {
      router.replace("/login");
    }
  }, [isLoading, isAuthenticated, router]);

  useEffect(() => {
    if (messagesEndRef.current && typeof messagesEndRef.current.scrollIntoView === "function") {
      messagesEndRef.current.scrollIntoView({ behavior: "smooth" });
    }
  }, [messages]);

  const handleSend = async () => {
    const question = input.trim();
    if (!question || sending) return;

    const userMsg: Message = {
      id: crypto.randomUUID(),
      role: "user",
      content: question,
    };

    setMessages((prev) => [...prev, userMsg]);
    setInput("");
    setSending(true);

    try {
      const response = await askQuestion({ question, language });
      const assistantMsg: Message = {
        id: crypto.randomUUID(),
        role: "assistant",
        content: response.answer,
        response,
      };
      setMessages((prev) => [...prev, assistantMsg]);
    } catch {
      const errorMsg: Message = {
        id: crypto.randomUUID(),
        role: "assistant",
        content: t("common.error", language),
      };
      setMessages((prev) => [...prev, errorMsg]);
    } finally {
      setSending(false);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent) => {
    if (e.key === "Enter" && !e.shiftKey) {
      e.preventDefault();
      handleSend();
    }
  };

  if (isLoading || !isAuthenticated) {
    return (
      <div className="flex min-h-[calc(100vh-3.5rem)] items-center justify-center">
        <p className="text-zinc-500">{t("common.loading", language)}</p>
      </div>
    );
  }

  return (
    <div className="mx-auto flex h-[calc(100vh-3.5rem-3rem)] max-w-3xl flex-col px-4 sm:px-6">
      <h1 className="py-4 text-2xl font-bold text-zinc-900">
        {t("chat.title", language)}
      </h1>

      {/* Messages */}
      <div className="flex-1 overflow-y-auto" data-testid="chat-messages" aria-live="polite">
        {messages.length === 0 && (
          <div className="flex h-full items-center justify-center">
            <p className="text-sm text-zinc-400">
              {t("chat.placeholder", language)}
            </p>
          </div>
        )}

        {messages.map((msg) => (
          <div
            key={msg.id}
            className={`mb-4 ${msg.role === "user" ? "text-right" : "text-left"}`}
          >
            <div
              className={`inline-block max-w-[85%] rounded-lg px-4 py-3 text-sm ${
                msg.role === "user"
                  ? "bg-zinc-900 text-white"
                  : "bg-zinc-100 text-zinc-900"
              }`}
            >
              <p className="whitespace-pre-wrap">{msg.content}</p>

              {msg.response && (
                <div className="mt-3 border-t border-zinc-200 pt-2">
                  {/* Citations */}
                  {msg.response.citations.length > 0 && (
                    <div className="mb-2">
                      <p className="text-xs font-medium text-zinc-500">
                        {t("chat.sources", language)}
                      </p>
                      <ul className="mt-1 space-y-0.5">
                        {msg.response.citations.map((cite, i) => (
                          <li key={i} className="text-xs text-zinc-500">
                            {cite.sourceUrl &&
                            (cite.sourceUrl.startsWith("https://") ||
                              cite.sourceUrl.startsWith("http://")) ? (
                              <a
                                href={cite.sourceUrl}
                                target="_blank"
                                rel="noopener noreferrer"
                                className="underline hover:text-zinc-700"
                              >
                                {cite.sourceFile}
                              </a>
                            ) : (
                              cite.sourceFile
                            )}
                          </li>
                        ))}
                      </ul>
                    </div>
                  )}

                  {/* Confidence */}
                  <p className="text-xs text-zinc-400">
                    {t("chat.confidence", language)} {msg.response.confidence}
                  </p>

                  {/* Disclaimer */}
                  <p
                    className="mt-1 text-xs italic text-zinc-400"
                    data-testid="chat-disclaimer"
                  >
                    {msg.response.disclaimer}
                  </p>
                </div>
              )}
            </div>
          </div>
        ))}

        {sending && (
          <div className="mb-4 text-left">
            <div className="inline-block rounded-lg bg-zinc-100 px-4 py-3 text-sm text-zinc-500">
              {t("chat.thinking", language)}
            </div>
          </div>
        )}

        <div ref={messagesEndRef} />
      </div>

      {/* Input */}
      <div className="border-t border-zinc-200 py-4">
        <div className="flex gap-2">
          <label htmlFor="chat-input" className="sr-only">
            {t("chat.placeholder", language)}
          </label>
          <input
            id="chat-input"
            type="text"
            value={input}
            onChange={(e) => setInput(e.target.value)}
            onKeyDown={handleKeyDown}
            placeholder={t("chat.placeholder", language)}
            disabled={sending}
            className="flex-1 rounded border border-zinc-300 px-3 py-2 text-sm text-zinc-900 placeholder-zinc-400 focus:border-zinc-500 focus:outline-none focus:ring-1 focus:ring-zinc-500 disabled:opacity-50"
          />
          <button
            onClick={handleSend}
            disabled={!input.trim() || sending}
            className="rounded bg-zinc-900 px-4 py-2 text-sm font-medium text-white hover:bg-zinc-800 disabled:opacity-50"
          >
            {t("chat.send", language)}
          </button>
        </div>
      </div>
    </div>
  );
}
