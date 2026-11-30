


// src/components/main/Main.jsx
import React from 'react';
import Sidebar from './Sidebar/Sidebar';
import Menu from './Menu/Menu';
import './Main.css';

// 1. IMPORT THE JSON FILE HERE
import menuData from '../../menu.json';

const Main = () => {
    return (
        <div className="main-container">
            <Sidebar />
            <div className="content">
                <h1>Addis Eats Dashboard</h1>
                {/* 2. PASS THE DATA AS A PROP NAMED 'dishes' */}
                <Menu dishes={menuData} />
            </div>
        </div>
    );
};

export default Main;