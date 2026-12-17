import { HttpTransportType, HubConnectionBuilder, LogLevel, type HubConnection } from '@microsoft/signalr';

import { API_URL, type AppNotification } from '@/api';

const RETRY_MS = [500, 1000, 2000, 5000, 10_000];

/**
 * Uygulama açıkken API ile kesintisiz bağlantı: bildirim geldiği anda iletilir.
 * Bağlantı koparsa kendisi yeniden kurar; her kuruluşta `onConnected` çağrılır ki arada kaçanlar yüklensin.
 */
export function connectRealtime(token: string, handlers: { onNotification: (n: AppNotification) => void; onConnected: () => void }) {
  let current: HubConnection | null = null;
  let timer: ReturnType<typeof setTimeout> | undefined;
  let attempt = 0;
  let connected = false;

  function open() {
    clearTimeout(timer);
    const connection = new HubConnectionBuilder()
      .withUrl(`${API_URL}/hubs/notifications`, {
        accessTokenFactory: () => token,
        transport: HttpTransportType.WebSockets,
        skipNegotiation: true,
      })
      .configureLogging(LogLevel.None)
      .build();
    current = connection;

    const retry = () => {
      if (current !== connection) return;
      connected = false;
      timer = setTimeout(open, RETRY_MS[Math.min(attempt++, RETRY_MS.length - 1)]);
    };
    connection.on('notification', (n: AppNotification) => {
      if (current === connection) handlers.onNotification(n);
    });
    connection.onclose(retry);
    connection
      .start()
      .then(() => {
        if (current !== connection) return void connection.stop();
        attempt = 0;
        connected = true;
        handlers.onConnected();
      })
      .catch(retry);
  }

  function close() {
    clearTimeout(timer);
    const old = current;
    current = null;
    connected = false;
    old?.stop().catch(() => undefined);
  }

  open();
  return {
    isConnected: () => connected,
    /** Telefon uygulamayı arka planda dondurduğunda bağlantı sessizce ölür; öne gelince yenisi kurulur. */
    reconnect: () => {
      close();
      attempt = 0;
      open();
    },
    close,
  };
}
