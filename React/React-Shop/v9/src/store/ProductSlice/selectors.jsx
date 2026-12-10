export const selectorProducts = (state) => state.products.data;
export const selectorProductsLoadStatus = (state) => state.products.status;
export const selectorChangingProduct = (state) =>
	state.products.changingProduct;
