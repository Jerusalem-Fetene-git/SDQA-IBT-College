// src/OrderForm.jsx
import { useState } from "react";

export function OrderForm() {
  // One state object for multiple fields
  const [form, setForm] = useState({
    name: "",
    phone: "",
    area: "Bole"
  });

  function handleChange(e) {
    const { name, value } = e.target;
    setForm(prevForm => ({ ...prevForm, [name]: value }));
  }

  // Live regex validation for TeleBirr phone format (09xxxxxxxx or +2519xxxxxxxx)
  const isValidPhone = /^(?:\+251|0)9\d{8}$/.test(form.phone);

  function handleSubmit(e) {
    e.preventDefault();
    alert(`Order submitted successfully for ${form.name} in ${form.area}!`);
  }

  return (
    <form onSubmit={handleSubmit} style={{ marginTop: "30px", background: "#f9f9f9", padding: "20px" }}>
      <h3>Delivery Information</h3>
      
      <div>
        <label>Name: </label>
        <input
          name="name"
          value={form.name}
          onChange={handleChange}
          placeholder="Your name"
        />
      </div>

      <div style={{ marginTop: "10px" }}>
        <label>TeleBirr Phone: </label>
        <input
          name="phone"
          value={form.phone}
          onChange={handleChange}
          placeholder="09... or +2519..."
        />
        {form.phone && !isValidPhone && (
          <p style={{ color: "red", fontSize: "0.85rem" }}>Use valid format: 09… or +2519…</p>
        )}
      </div>

      <div style={{ marginTop: "10px" }}>
        <label>Area: </label>
        <select name="area" value={form.area} onChange={handleChange}>
          <option value="Bole">Bole</option>
          <option value="Piassa">Piassa</option>
          <option value="Kazanchis">Kazanchis</option>
          <option value="CMC">CMC</option>
        </select>
      </div>

      <button type="submit" disabled={!isValidPhone || !form.name} style={{ marginTop: "15px" }}>
        Pay with TeleBirr
      </button>
    </form>
  );
}