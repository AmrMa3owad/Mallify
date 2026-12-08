import { safeReturnUrl } from './return-url';

describe('safeReturnUrl', () => {
  it('allows paths inside the app', () => {
    expect(safeReturnUrl('/checkout')).toBe('/checkout');
  });

  it('rejects other sites and missing values', () => {
    expect(safeReturnUrl('https://evil.example')).toBe('/');
    expect(safeReturnUrl('//evil.example')).toBe('/');
    expect(safeReturnUrl(undefined, '/admin')).toBe('/admin');
  });
});
