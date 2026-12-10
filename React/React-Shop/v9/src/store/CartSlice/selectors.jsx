export const selectorCart = (state) => state.cart.cart;

export const selectorProductById = (id) => 
    (state) => state.cart.cart.find((element) => element.product.id === id);