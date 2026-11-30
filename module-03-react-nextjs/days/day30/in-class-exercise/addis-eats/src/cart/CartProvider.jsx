import React, { createContext, useReducer, useMemo, useContext } from 'react';
import { cartReducer, initialState } from './cartReducer';

const CartContext = createContext();

export const CartProvider = ({ children }) => {
  const [items, dispatch] = useReducer(cartReducer, initialState);

  // Memoize the total price calculation
  const total = useMemo(() => {
    return items.reduce((acc, item) => acc + item.price * item.quantity, 0);
  }, [items]);

  // Memoize the context value to prevent unnecessary re-renders of consumers
  const value = useMemo(() => ({
    items,
    dispatch,
    total
  }), [items, total]);

  return (
    <CartContext.Provider value={value}>
      {children}
    </CartContext.Provider>
  );
};

// Custom hook for easier context consumption
export const useCart = () => useContext(CartContext);