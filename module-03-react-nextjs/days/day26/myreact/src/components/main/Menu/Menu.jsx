import React from 'react';
import Dish from '../Dish/Dish';
import './Menu.css';

const Menu = ({ items }) => {
  return (
    <div className="menu-grid">
      {items.map((item) => (
        <Dish key={item.id} {...item} />
      ))}
    </div>
  );
};

export default Menu;