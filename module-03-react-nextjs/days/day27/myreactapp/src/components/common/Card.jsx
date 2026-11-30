import React from 'react';
import './Card.css';

// Using the 'children' prop to create a reusable UI shell
const Card = ({ children }) => {
  return <div className="card-wrapper">{children}</div>;
};

export default Card;