import { toHttpParams } from './http-params';

describe('toHttpParams', () => {
  it('keeps meaningful values and drops empty ones', () => {
    const params = toHttpParams({
      search: 'lamp',
      page: 2,
      inStockOnly: true,
      categoryId: undefined,
      sort: '',
      flag: false,
    });

    expect(params.toString()).toBe('search=lamp&page=2&inStockOnly=true');
  });
});
