import React from 'react';
import './Dish.css';

const Dish = ({ name, category, price, spicy }) => {
  return (
    <div className="dish-card">
      <div className="dish-info">
        <div className="dish-header">
          <h3>{name}</h3>
          {spicy && <span className="spicy-tag">🌶️ Spicy</span>}
        </div>
        <p className="category-tag">{category}</p>
        <div className="dish-footer">
          <span className="price">${price}</span>
          <button className="add-btn">Add to Cart</button>
        </div>
      </div>
    </div>
  );
};

export default Dish;