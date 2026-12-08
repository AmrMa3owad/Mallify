/** Only allow returning to pages inside this app, never to another site. */
export function safeReturnUrl(returnUrl: string | undefined, fallback = '/'): string {
  return returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//')
    ? returnUrl
    : fallback;
}
