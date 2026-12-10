import { useEffect, useState } from "react";
import { ProductContext } from ".";

import axios from "axios";

const ProductContextProvider = ({ children }) => {
	const [changingProduct, setChangingProduct] = useState(null);
	const [products, setProducts] = useState([]);
	const [cart, setCart] = useState([]);

	useEffect(() => {
		const API_URL = import.meta.env.VITE_SERVER_API;

		axios
			.get(API_URL)
			.then(({ data }) => {
				const adoptedData = data.map((elem) => ({
					id: elem.id,
					name: elem.title,
					price: elem.price,
					paragraph: elem.description,
				}));
				setProducts(adoptedData);
			})
			.catch((err) => console.log(err));
	}, []);

	function deleteProduct(id) {
		setProducts(products.filter((elem) => elem.id !== id));
	}

	function changeProduct(product) {
		setProducts((prev) =>
			prev.map((elem) => (elem.id === product.id ? product : elem))
		);
	}

	function updateProduct(id) {
		setChangingProduct(products.find((e) => e.id === id));
	}

	function addProduct(product) {
		setProducts((prev) => [product, ...prev]);
	}

	const productContextValue = {
		products,
		setProducts,
		deleteProduct,
		updateProduct,
		changeProduct,
		addProduct,
		changingProduct,

		cart,
		setCart,
		setCartState: setCart,

		modals: {},
	};

	return (
		<ProductContext.Provider value={productContextValue}>
			{children}
		</ProductContext.Provider>
	);
};

export default ProductContextProvider;
