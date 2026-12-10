import { configureStore, applyMiddleware, compose } from "@reduxjs/toolkit";
import modalReducer from "./ModalSlice";
import cartReducer from "./CartSlice";
import productReducer from "./ProductSlice";
import { productApi } from "./api";

const composeEnhancers =
	typeof window === "object" && window.__REDUX_DEVTOOLS_EXTENSION_COMPOSE__
		? window.__REDUX_DEVTOOLS_EXTENSION_COMPOSE__({
				// Specify extension’s options like name, actionsDenylist, actionsCreators, serialize...
		  })
		: compose;

const enhancer = composeEnhancers(
	applyMiddleware()
	// other store enhancers if any
);

const store = configureStore({
	reducer: {
		modals: modalReducer,
		cart: cartReducer,
		// products: productReducer
		[productApi.reducerPath]: productApi.reducer,
	},
	middleware: (getDefaultMiddleware) =>
		getDefaultMiddleware().concat(productApi.middleware),
	enhancer,
});

export default store;
