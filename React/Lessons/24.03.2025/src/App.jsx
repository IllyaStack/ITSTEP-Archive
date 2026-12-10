import { useState } from "react";

import Header from "./components/Header";
import ProductList from "./components/ProductList";
import Footer from "./components/Footer";

import { data } from "./data";
import Cart from "./components/Cart";
const products = data;
// const products = [];



function App() {
	const [showCart, setShowCart] = useState(false);
	const [cart, setCart] = useState([]);

	const cartItems = [];

	function updateCart()

	for(let i = 0; i < products.length; i++)
	{
		for(let j = 0; j < cart.length; j++)
		{
			if(products[i].id === cart[j].id)
			{
				cartItems.push({product: products[i], count: cart[j].count});
			}
		}
	}

	function showCartHandler()
	{
		if(cart.length !== 0)
			setShowCart(true)
	}

	return (
		<>
			<Header cart={cart} setShowCart={showCartHandler} />
			<Cart
				show={showCart}
				cart={cartItems}
				setClosed={() => setShowCart(false)}
			/>
			<ProductList products={products} setCartState={setCart} />
			<Footer />
		</>
	);
}

export default App;
