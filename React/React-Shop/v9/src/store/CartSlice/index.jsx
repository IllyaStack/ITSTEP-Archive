import { createSlice } from "@reduxjs/toolkit";

export const cartSlice = createSlice({
    name: "cart",
    initialState: { cart: [] },
    reducers: {
        addToCart: (state, action) => {
            state.cart.push(action.payload);
        },
        deleteFromCart: () => {

        },
        updateCart: () => {
            
        }
    }
});

export const { addToCart, deleteFromCart, updateCart } = cartSlice.actions;

export default cartSlice.reducer;