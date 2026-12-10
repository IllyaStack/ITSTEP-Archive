import { useRef, useState } from "react";

import Header from "./components/Header";
import ProductList from "./components/ProductList";
import Footer from "./components/Footer";

import { data } from "./data";
import Cart from "./components/Cart";
import ModalWindow from "./components/ModalWindow";
import { Button } from "react-bootstrap";
import AddForm from "./components/AddForm";

const products = data;
//const products = [];

function App() {
	const [showCart, setShowCart] = useState(false);
	const [showForm, setShowForm] = useState(false);
	const [cart, setCart] = useState([]);
	const [showAddingProduct, setShowAddingProduct] = useState(true);

	function showCartHandler() {
		if (cart.length !== 0) setShowCart(true);
	}

	const addNewProductHandler = () => {
		setShowForm(!showForm);
	};

	return (
		<>
			<Header cart={cart} setShowCart={showCartHandler} />

			<div className="container my-5">
				<Button onClick={addNewProductHandler}>Add new product</Button>
			</div>

			<ModalWindow show={showForm} setClosed={() => setShowForm(false)}>
				<AddForm />
			</ModalWindow>

			<ProductList products={products} cart={cart} setCartState={setCart} />

			<Footer />

			<ModalWindow show={showCart} setClosed={() => setShowCart(false)}>
				<Cart cart={cart} setCart={setCart} />
			</ModalWindow>
		</>
	);
}

export default App;
