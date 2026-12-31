globalThis.addEventListener('push', event => {
  const payload = event.data ? event.data.json() : {};
  const title = payload.title || 'Hotel task update';
  event.waitUntil(globalThis.registration.showNotification(title, {
    body: payload.body || 'There is a new housekeeping task update.',
    data: { url: payload.url || '/housekeeping' },
    tag: payload.tag || 'housekeeping-task',
  }));
});

globalThis.addEventListener('notificationclick', event => {
  event.notification.close();
  const target = new globalThis.URL(event.notification.data?.url || '/housekeeping', globalThis.location.origin).href;
  event.waitUntil(globalThis.clients.matchAll({ type: 'window', includeUncontrolled: true }).then(clients => {
    const existing = clients.find(client => client.url.startsWith(globalThis.location.origin));
    return existing ? existing.navigate(target).then(() => existing.focus()) : globalThis.clients.openWindow(target);
  }));
});
