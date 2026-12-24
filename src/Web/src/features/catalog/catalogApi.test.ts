import { describe, expect, it, vi } from 'vitest';
import { listCatalogItems } from './catalogApi';

vi.stubGlobal('fetch', vi.fn(async () => new Response(JSON.stringify({ items: [], page: 1, pageSize: 20, totalCount: 0 }), { status: 200 })));

describe('catalog API', () => {
  it('loads the catalog page', async () => {
    await expect(listCatalogItems()).resolves.toMatchObject({ items: [], totalCount: 0 });
  });
});
