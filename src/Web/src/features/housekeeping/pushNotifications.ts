import { getPushPublicKey, registerPushSubscription, removePushSubscription } from './housekeepingApi';

function decodeApplicationServerKey(value: string) {
  const padding = '='.repeat((4 - value.length % 4) % 4);
  const base64 = `${value.replace(/-/g, '+').replace(/_/g, '/')}${padding}`;
  const raw = window.atob(base64);
  return Uint8Array.from(raw, character => character.charCodeAt(0));
}

export async function enablePushNotifications() {
  if (!('serviceWorker' in navigator) || !('PushManager' in window) || !('Notification' in window)) {
    throw new Error('Push notifications are not supported by this browser.');
  }

  const { publicKey } = await getPushPublicKey();
  if (!publicKey) throw new Error('Push notifications are not configured yet.');

  const permission = await Notification.requestPermission();
  if (permission !== 'granted') throw new Error('Allow notifications in your browser to receive urgent task alerts.');

  const registration = await navigator.serviceWorker.register('/service-worker.js');
  const subscription = await registration.pushManager.getSubscription() ?? await registration.pushManager.subscribe({
    userVisibleOnly: true,
    applicationServerKey: decodeApplicationServerKey(publicKey),
  });
  const serialized = subscription.toJSON();
  const keys = serialized.keys;
  if (!serialized.endpoint || !keys?.p256dh || !keys.auth) throw new Error('The browser returned an incomplete push subscription.');
  await registerPushSubscription({ endpoint: serialized.endpoint, p256dh: keys.p256dh, auth: keys.auth });
}

export async function disablePushNotifications() {
  if (!('serviceWorker' in navigator)) return;
  const registration = await navigator.serviceWorker.getRegistration('/service-worker.js');
  const subscription = await registration?.pushManager.getSubscription();
  if (!subscription) return;
  await removePushSubscription(subscription.endpoint);
  await subscription.unsubscribe();
}

export async function hasPushSubscription() {
  if (!('serviceWorker' in navigator)) return false;
  const registration = await navigator.serviceWorker.getRegistration('/service-worker.js');
  return Boolean(await registration?.pushManager.getSubscription());
}
