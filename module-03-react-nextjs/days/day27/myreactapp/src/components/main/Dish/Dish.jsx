// src/components/main/Dish/Dish.jsx
import React from 'react';
import PropTypes from 'prop-types';
import './Dish.css';

const Dish = ({ name, category, price, spicy, currency = "ETB" }) => {
    return (
        <div className="dish-card">
            <div className="dish-tag">{category}</div>
            <div className="dish-body">
                <div className="dish-title-row">
                    <h3>{name}</h3>
                    {/* Conditional rendering for spicy badge */}
                    {spicy && <span className="badge-spicy">🌶️ Spicy</span>}
                </div>
                <div className="dish-price-row">
                    <span className="price">{price} <small>{currency}</small></span>
                    <button className="add-btn">Add +</button>
                </div>
            </div>
        </div>
    );
};

Dish.propTypes = {
    name: PropTypes.string.isRequired,
    price: PropTypes.number.isRequired,
    category: PropTypes.string,
    spicy: PropTypes.bool
};

export default Dish;