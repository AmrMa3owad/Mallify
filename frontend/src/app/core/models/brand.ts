/** Brand settings served by the API (GET /api/brand). Rebrand the app by changing them on the server. */
export interface Brand {
  name: string;
  tagline: string;
  description: string;
  logoUrl: string | null;
  primaryColor: string;
  accentColor: string;
  currency: string;
  locale: string;
  supportEmail: string | null;
}
