export interface ErrorResponse {
  title: string;
  status: number;
  detail: string;
  errors?: Record<string, string[]>;
}

export function extractError(err: unknown, fallback: string): string {
  const body = (err as { error?: ErrorResponse })?.error;
  if (!body) return fallback;

  if (body.errors) {
    const messages = Object.values(body.errors).flat();
    if (messages.length > 0) return messages.join('. ');
  }

  return body.detail || body.title || fallback;
}
