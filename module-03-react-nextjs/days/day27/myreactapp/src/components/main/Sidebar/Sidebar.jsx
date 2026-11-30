// src/components/main/Sidebar/Sidebar.jsx
import React from 'react';
import './Sidebar.css';

const Sidebar = ({ categories, activeCategory, onSelectCategory }) => {
    return (
        <aside className="sidebar">
            <div className="sidebar-logo">AddisEats</div>
            <ul className="category-menu">
                {categories.map(cat => (
                    <li
                        key={cat}
                        className={activeCategory === cat ? 'active' : ''}
                        onClick={() => onSelectCategory(cat)}
                    >
                        {cat}
                    </li>
                ))}
            </ul>
        </aside>
    );
};

export default Sidebar;