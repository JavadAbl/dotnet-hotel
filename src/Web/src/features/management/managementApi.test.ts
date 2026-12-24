import { describe, expect, it, vi } from 'vitest';
import { createGuest, listRooms } from './managementApi';

describe('management API', () => {
  it('encodes guest creation payloads', async () => {
    const fetchMock = vi.fn(async (input: RequestInfo | URL, init?: RequestInit) => {
      void input;
      void init;
      return new Response(JSON.stringify({ id: 'guest-1', name: 'Jane' }), { status: 201, headers: { 'Content-Type': 'application/json' } });
    });
    vi.stubGlobal('fetch', fetchMock);

    await createGuest({ name: 'Jane', email: 'jane@example.com', phone: null, nationality: null, dateOfBirth: null, address: null, identityDocumentType: null, identityDocumentNumber: null, notes: null });

    expect(fetchMock).toHaveBeenCalledWith('/api/v1/guests', expect.objectContaining({ method: 'POST', body: expect.stringContaining('jane@example.com') }));
  });

  it('adds room filters to list requests', async () => {
    const fetchMock = vi.fn<(input: RequestInfo | URL, init?: RequestInit) => Promise<Response>>(async (input, init) => {
      void input;
      void init;
      return new Response(JSON.stringify({ items: [], page: 1, pageSize: 20, totalCount: 0 }), { status: 200 });
    });
    vi.stubGlobal('fetch', fetchMock);

    await listRooms('10', 'room-type-1', 'Cleaning');

    expect(String(fetchMock.mock.calls[0][0])).toContain('search=10');
    expect(String(fetchMock.mock.calls[0][0])).toContain('roomTypeId=room-type-1');
    expect(String(fetchMock.mock.calls[0][0])).toContain('housekeepingStatus=Cleaning');
  });
});
