// app/api/orders/[id]/stream/route.js

export const dynamic = "force-dynamic";

export async function GET(request, { params }) {
  const { id } = params;

  // Initial order reference points around Addis Ababa (Bole area)
  const steps = [
    {
      status: "preparing",
      label: "Kitchen is preparing your order",
      progress: 25,
      courier: { name: "Almaz T.", lat: 8.9912, lng: 38.7845 },
      eta: "18:40",
    },
    {
      status: "picked_up",
      label: "Courier picked up your package at Bole Medhanealem",
      progress: 50,
      courier: { name: "Almaz T.", lat: 8.9950, lng: 38.7896 },
      eta: "18:32",
    },
    {
      status: "on_the_way",
      label: "Courier is on the way (Atlas Hotel round)",
      progress: 75,
      courier: { name: "Almaz T.", lat: 9.0065, lng: 38.7820 },
      eta: "18:20",
    },
    {
      status: "delivered",
      label: "Delivered to Customer",
      progress: 100,
      courier: { name: "Almaz T.", lat: 9.0150, lng: 38.7800 },
      eta: "Delivered",
    },
  ];

  let stepIndex = 0;
  let intervalId;

  const stream = new ReadableStream({
    start(controller) {
      const sendEvent = (payload) => {
        // SSE standard: 'data: <json>\n\n'
        const message = `data: ${JSON.stringify(payload)}\n\n`;
        controller.enqueue(new TextEncoder().encode(message));
      };

      // 1. Immediately send initial state
      sendEvent({
        orderId: id,
        timestamp: new Date().toISOString(),
        ...steps[stepIndex],
      });

      // 2. Stream subsequent updates every 4 seconds until delivered
      intervalId = setInterval(() => {
        stepIndex++;
        if (stepIndex < steps.length) {
          sendEvent({
            orderId: id,
            timestamp: new Date().toISOString(),
            ...steps[stepIndex],
          });

          if (steps[stepIndex].status === "delivered") {
            clearInterval(intervalId);
            controller.close();
          }
        }
      }, 4000);
    },
    cancel() {
      clearInterval(intervalId);
    },
  });

  return new Response(stream, {
    headers: {
      "Content-Type": "text/event-stream",
      "Cache-Control": "no-cache, no-transform",
      Connection: "keep-alive",
    },
  });
}