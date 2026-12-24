import { apiFetch } from '../../api/client';

export type CatalogItem = {
  id: string;
  name: string;
  description: string | null;
  isActive: boolean;
  createdAtUtc: string;
  updatedAtUtc: string;
};

export type CatalogPage = {
  items: CatalogItem[];
  page: number;
  pageSize: number;
  totalCount: number;
};

export function listCatalogItems() {
  return apiFetch<CatalogPage>('/api/v1/catalog/items');
}

export function createCatalogItem(name: string, description: string) {
  return apiFetch<CatalogItem>('/api/v1/catalog/items', {
    method: 'POST',
    body: JSON.stringify({ name, description }),
  });
}

export function updateCatalogItem(id: string, name: string, description: string, isActive: boolean) {
  return apiFetch<CatalogItem>(`/api/v1/catalog/items/${id}`, {
    method: 'PUT',
    body: JSON.stringify({ name, description, isActive }),
  });
}

export function deleteCatalogItem(id: string) {
  return apiFetch<void>(`/api/v1/catalog/items/${id}`, { method: 'DELETE' });
}
