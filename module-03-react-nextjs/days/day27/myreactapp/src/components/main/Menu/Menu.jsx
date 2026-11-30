// src/components/main/Menu/Menu.jsx
import React from 'react';
import Dish from '../Dish/Dish';
import './Menu.css';

// 3. RECEIVE THE 'dishes' PROP
const Menu = ({ dishes }) => {
    return (
        <div className="menu-grid">
            {/* 4. MAP THROUGH THE ARRAY */}
            {dishes.map((item) => (
                <Dish
                    key={item.id}
                    name={item.name}
                    price={item.price}
                    category={item.category}
                    spicy={item.spicy}
                />
            ))}
        </div>
    );
};

export default Menu;