// src/CategoryBar.jsx
export function CategoryBar({ selected, onSelect }) {
  const cats = ["All", "Main", "Vegan", "Grill"];

  return (
    <div className="category-bar" style={{ margin: "20px 0" }}>
      {cats.map(cat => (
        <button
          key={cat}
          className={cat === selected ? "chip on" : "chip"}
          style={{
            marginRight: "10px",
            padding: "8px 16px",
            background: cat === selected ? "#0070f3" : "#e0e0e0",
            color: cat === selected ? "#fff" : "#000",
            border: "none",
            borderRadius: "4px",
            cursor: "pointer"
          }}
          onClick={() => onSelect(cat)}
        >
          {cat}
        </button>
      ))}
    </div>
  );
}