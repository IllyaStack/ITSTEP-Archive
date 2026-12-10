import { useState } from "react";

import Header from "./components/Header";
import ProductList from "./components/ProductList";
import Footer from "./components/Footer";

import { data } from "./data";

function App() {
	const [cartCount, setCartCount] = useState(0);

	console.log("render APP");

	return (
		<>
			<Header cartCount={cartCount} />
			<ProductList
				products={data}
				cartCountState={{ cartCount, setCartCount }}
			/>
			<Footer />
		</>
	);
}

export default App;
