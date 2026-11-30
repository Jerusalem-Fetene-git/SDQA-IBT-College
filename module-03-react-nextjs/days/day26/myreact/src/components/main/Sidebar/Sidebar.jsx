import React from 'react';
import './Sidebar.css';

const Sidebar = ({ categories, filterItems, activeCategory }) => {
  return (
    <aside className="sidebar">
      <h3>Categories</h3>
      <ul className="category-list">
        {categories.map((cat) => (
          <li 
            key={cat} 
            className={activeCategory === cat ? 'active' : ''}
            onClick={() => filterItems(cat)}
          >
            {cat}
          </li>
        ))}
      </ul>
    </aside>
  );
};

export default Sidebar;