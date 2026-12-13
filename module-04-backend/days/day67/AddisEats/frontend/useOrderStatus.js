import { useEffect, useRef, useState } from "react";
import * as signalR from "@microsoft/signalr";

const API_BASE = "https://localhost:7001";

export function useOrderStatus(orderId, getAccessToken) {
  const [order, setOrder] = useState(null);
  const [connectionState, setConnectionState] = useState("connecting"); // connecting | live | reconnecting | polling
  const [error, setError] = useState(null);
  const lastSequenceRef = useRef(0);

  useEffect(() => {
    if (!orderId) return;

    let stopped = false;
    let pollTimer = null;

    async function fetchOrderOverHttp() {
      const token = await getAccessToken();
      const res = await fetch(`${API_BASE}/api/v1/orders/${orderId}`, {
        headers: { Authorization: `Bearer ${token}` },
      });
      if (!res.ok) return;
      const latest = await res.json();
      if (!stopped) {
        setOrder(latest);
      }
    }

    function startPollingFallback() {
      if (stopped || pollTimer) return;
      setConnectionState("polling");
      pollTimer = setInterval(fetchOrderOverHttp, 10000);
    }

    const connection = new signalR.HubConnectionBuilder()
      .withUrl(`${API_BASE}/hubs/orders`, {
        accessTokenFactory: () => getAccessToken(),
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000])
      .build();

    connection.on("OrderStatusChanged", (payload) => {
      if (stopped) return;
      if (payload.sequence && payload.sequence <= lastSequenceRef.current) {
        return; // Discard out-of-order stale updates
      }
      if (payload.sequence) {
        lastSequenceRef.current = payload.sequence;
      }
      setOrder((prev) =>
        prev
          ? { ...prev, status: payload.status }
          : { id: payload.orderId, status: payload.status }
      );
    });

    connection.onreconnecting(() => {
      if (!stopped) setConnectionState("reconnecting");
    });

    // Reconnect and reconcile: re-join group AND refetch current state over HTTP
    connection.onreconnected(async () => {
      if (stopped) return;
      try {
        await connection.invoke("Watch", orderId);
        await fetchOrderOverHttp();
        setConnectionState("live");
      } catch (err) {
        setError(err.message);
      }
    });

    connection.onclose(() => {
      if (!stopped) startPollingFallback();
    });

    async function start() {
      try {
        await fetchOrderOverHttp();
        await connection.start();
        await connection.invoke("Watch", orderId);
        if (!stopped) setConnectionState("live");
      } catch (err) {
        if (!stopped) {
          setError(err.message);
          startPollingFallback();
        }
      }
    }

    start();

    return () => {
      stopped = true;
      if (pollTimer) clearInterval(pollTimer);
      connection.stop();
    };
  }, [orderId, getAccessToken]);

  return { order, connectionState, error };
}