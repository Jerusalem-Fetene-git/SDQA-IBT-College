export const initialState = [];

export const cartReducer = (state, action) => {
  switch (action.type) {
    case 'ADD':
      const existingItem = state.find(item => item.id === action.payload.id);
      if (existingItem) {
        return state.map(item =>
          item.id === action.payload.id
            ? { ...item, quantity: item.quantity + 1 }
            : item
        );
      }
      return [...state, { ...action.payload, quantity: 1 }];

    case 'REMOVE':
      // Filters out the item completely
      return state.filter(item => item.id !== action.payload.id);

    case 'CLEAR':
      return initialState;

    default:
      return state;
  }
};