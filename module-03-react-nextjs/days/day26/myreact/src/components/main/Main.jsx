import React, { useState } from 'react';
import Sidebar from './Sidebar/Sidebar';
import Menu from './Menu/Menu';
import Footer from './footer/Footer';
import menuData from '../../assets/menu.json';
import './Main.css';

const Main = () => {
  const [filteredMenu, setFilteredMenu] = useState(menuData);
  const [activeCategory, setActiveCategory] = useState('All');

  // Unique categories for the sidebar
  const categories = ['All', ...new Set(menuData.map(item => item.category))];

  const filterItems = (category) => {
    setActiveCategory(category);
    if (category === 'All') {
      setFilteredMenu(menuData);
    } else {
      const newItems = menuData.filter((item) => item.category === category);
      setFilteredMenu(newItems);
    }
  };

  return (
    <main className="main-container">
      <Sidebar 
        categories={categories} 
        filterItems={filterItems} 
        activeCategory={activeCategory} 
      />
      <section className="content-area">
        <h2 className="category-title">{activeCategory} Dishes</h2>
        <Menu items={filteredMenu} />
        <Footer />
      </section>
    </main>
  );
};

export default Main;