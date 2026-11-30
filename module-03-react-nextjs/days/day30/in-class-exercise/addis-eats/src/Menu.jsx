import React, { useState, useMemo } from 'react';
import useFetch from './hooks/useFetch';
import { useCart } from './cart/CartProvider';

// Sub-component: Header with Badge (Requirement: useContext)
const Header = () => {
  const { items } = useCart();
  const count = items.reduce((acc, item) => acc + item.quantity, 0);
  return (
    <header className="header">
      <h1>Addis Eats</h1>
      <div className="badge">🛒 Cart: {count} items</div>
    </header>
  );
};

// Sub-component: Checkout Panel (Requirement: useContext)
const CheckoutPanel = () => {
  const { items, total, dispatch } = useCart();
  if (items.length === 0) return <p>Your cart is empty.</p>;
  return (
    <div className="checkout">
      <h3>Your Order</h3>
      {items.map(item => (
        <div key={item.id}>
          {item.name} x{item.quantity} - ${(item.price * item.quantity).toFixed(2)}
          <button onClick={() => dispatch({ type: 'REMOVE', payload: item })}>x</button>
        </div>
      ))}
      <p><strong>Total: ${total.toFixed(2)}</strong></p>
      <button onClick={() => dispatch({ type: 'CLEAR' })}>Clear All</button>
    </div>
  );
};

const Menu = () => {
  const { data: dishes, loading, error } = useFetch('https://api.example.com/menu');
  const [category, setCategory] = useState('All');
  const { dispatch } = useCart();

  // Requirement: Sort/Filter with useMemo
  const filteredDishes = useMemo(() => {
    if (!dishes) return [];
    return category === 'All' 
      ? dishes 
      : dishes.filter(d => d.category === category);
  }, [dishes, category]);

  if (loading) return <p>Loading menu...</p>;
  if (error) return <p>Error: {error}</p>;

  const categories = ['All', ...new Set(dishes.map(d => d.category))];

  return (
    <div className="app-container">
      <Header />
      <nav>
        {categories.map(cat => (
          <button key={cat} onClick={() => setCategory(cat)} className={category === cat ? 'active' : ''}>
            {cat}
          </button>
        ))}
      </nav>
      <main>
        <div className="menu-list">
          {filteredDishes.map(dish => (
            <div key={dish.id} className="dish-card">
              <h4>{dish.name} - ${dish.price}</h4>
              <button onClick={() => dispatch({ type: 'ADD', payload: dish })}>Add to Cart</button>
            </div>
          ))}
        </div>
        <CheckoutPanel />
      </main>
    </div>
  );
};

export default Menu;