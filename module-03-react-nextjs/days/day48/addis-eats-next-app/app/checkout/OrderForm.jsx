// app/checkout/OrderForm.jsx
"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";

export default function OrderForm({ subtotal = 8800 }) {
  const router = useRouter();

  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [deliveryArea, setDeliveryArea] = useState("Bole");
  const [instructions, setInstructions] = useState("");

  const [errors, setErrors] = useState({});
  const [pending, setPending] = useState(false);
  const [orderId, setOrderId] = useState(null);

  // Validate Ethiopian phone numbers (Telebirr standard 09... / 07... or +251...)
  const validatePhone = (value) => {
    const cleaned = value.trim().replace(/\s+/g, "");
    const ethPhoneRegex = /^(\+251|0)[97]\d{8}$/;
    if (!ethPhoneRegex.test(cleaned)) {
      return "Enter a valid 10-digit Telebirr or Safaricom number (e.g., 0911234567)";
    }
    return null;
  };

  const handlePhoneBlur = () => {
    const err = validatePhone(phone);
    setErrors((prev) => ({ ...prev, phone: err }));
  };

  // onSubmit handles both button click AND keyboard 'Enter' submission (Slide 13)
  const handleSubmit = async (e) => {
    e.preventDefault();

    const phoneError = validatePhone(phone);
    if (phoneError || !fullName.trim()) {
      setErrors({
        phone: phoneError,
        fullName: !fullName.trim() ? "Full name is required" : null,
      });
      return;
    }

    // 1. Immediately disable button to prevent double submits (Slide 9)
    setPending(true);
    setErrors({});

    // 2. Client-generated idempotency key
    const idempotencyKey = `ord_${Date.now()}_${Math.random().toString(36).slice(2, 9)}`;

    try {
      // Simulated server submission
      await new Promise((res) => setTimeout(res, 1500));

      const generatedId = "ADD-" + Math.floor(1000 + Math.random() * 9000);
      setOrderId(generatedId);

      // Redirect directly to Day 47 real-time tracking page
      router.push(`/track/${generatedId}`);
    } catch (err) {
      setErrors({ server: "Failed to place order. Please try again." });
      setPending(false);
    }
  };

  return (
    <form
      onSubmit={handleSubmit}
      noValidate
      className="bg-white border border-slate-200 rounded-2xl p-6 shadow-sm space-y-5 max-w-md mx-auto"
    >
      <h2 className="text-xl font-bold text-slate-900 border-b pb-3">
        Delivery Details
      </h2>

      {errors.server && (
        <div
          role="alert"
          className="p-3 bg-red-50 text-red-700 text-xs rounded-lg border border-red-200"
        >
          {errors.server}
        </div>
      )}

      {/* Name Input */}
      <div>
        <label
          htmlFor="fullName"
          className="block text-xs font-semibold text-slate-700 uppercase mb-1.5"
        >
          Customer Name
        </label>
        <input
          id="fullName"
          type="text"
          required
          autoComplete="name"
          value={fullName}
          onChange={(e) => setFullName(e.target.value)}
          className={`w-full min-h-[44px] px-3.5 py-2 text-sm text-slate-900 bg-white border rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 ${
            errors.fullName ? "border-red-500" : "border-slate-300"
          }`}
          placeholder="e.g., Abebe Bikila"
        />
        {errors.fullName && (
          <p className="text-xs text-red-600 mt-1">{errors.fullName}</p>
        )}
      </div>

      {/* 
        Telebirr Phone Input:
        Uses type="tel" and inputMode="numeric" so phones open the numeric pad (Slide 13)
      */}
      <div>
        <label
          htmlFor="phone"
          className="block text-xs font-semibold text-slate-700 uppercase mb-1.5"
        >
          Phone Number (Telebirr / Safaricom)
        </label>
        <input
          id="phone"
          type="tel"
          inputMode="numeric"
          required
          autoComplete="tel"
          value={phone}
          onChange={(e) => setPhone(e.target.value)}
          onBlur={handlePhoneBlur}
          placeholder="0911223344"
          className={`w-full min-h-[44px] px-3.5 py-2 text-sm text-slate-900 bg-white border rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 ${
            errors.phone ? "border-red-500" : "border-slate-300"
          }`}
        />
        {errors.phone && (
          <p className="text-xs text-red-600 mt-1">{errors.phone}</p>
        )}
      </div>

      {/* Delivery Sub-city selection */}
      <div>
        <label
          htmlFor="subcity"
          className="block text-xs font-semibold text-slate-700 uppercase mb-1.5"
        >
          Delivery Zone (Addis Ababa)
        </label>
        <select
          id="subcity"
          value={deliveryArea}
          onChange={(e) => setDeliveryArea(e.target.value)}
          className="w-full min-h-[44px] px-3.5 py-2 text-sm text-slate-900 bg-white border border-slate-300 rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600"
        >
          <option value="Bole">Bole (Medhanealem, Atlas, Rwanda)</option>
          <option value="Kirkos">Kirkos (Kazanchis, Meskel Sq)</option>
          <option value="Yeka">Yeka (Megenagna, CMC)</option>
          <option value="Arada">Arada (Piazza, 4 Kilo)</option>
        </select>
      </div>

      {/* Delivery Notes */}
      <div>
        <label
          htmlFor="instructions"
          className="block text-xs font-semibold text-slate-700 uppercase mb-1.5"
        >
          Specific Delivery Instructions (Optional)
        </label>
        <textarea
          id="instructions"
          rows={2}
          value={instructions}
          onChange={(e) => setInstructions(e.target.value)}
          placeholder="Building name, landmark, gate code..."
          className="w-full px-3.5 py-2 text-sm text-slate-900 bg-white border border-slate-300 rounded-lg focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600"
        />
      </div>

      {/* Bill summary */}
      <div className="pt-2 border-t border-slate-100 flex items-center justify-between text-sm">
        <span className="text-slate-500">Total Billed</span>
        <span className="font-bold text-slate-900 text-lg">ETB {subtotal}</span>
      </div>

      {/* Submit Button with Pending State (Slides 9, 13) */}
      <button
        type="submit"
        disabled={pending}
        className="w-full min-h-[44px] py-3 px-4 bg-indigo-600 hover:bg-indigo-700 active:bg-indigo-800 disabled:bg-slate-300 disabled:cursor-not-allowed text-white font-semibold text-sm rounded-lg transition-all focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-indigo-600 focus-visible:ring-offset-2 flex items-center justify-center gap-2"
      >
        {pending ? (
          <>
            <span className="w-4 h-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
            <span>Placing order…</span>
          </>
        ) : (
          <span>Place Order (ETB {subtotal})</span>
        )}
      </button>
    </form>
  );
}