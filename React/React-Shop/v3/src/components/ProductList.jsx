import { useEffect, useState } from "react";
import Product from "./Product";
import Button from "react-bootstrap/Button";
import Cart from "./Cart";

const showPropertyTemplate = {
	showAs: "col-3",
	sortByPrice: false,
	sortByName: false,
};

const ProductList = ({ products, cart, setCartState }) => {
	const [isShowAll, setIsShowAll] = useState(false);
	const [showProperty, setShowProperty] = useState(showPropertyTemplate);
	const [tempProducts, setTempProducts] = useState([]);

	useEffect(() => {
		if (localStorage.getItem("products")) {
			setTempProducts(JSON.parse(localStorage.getItem("products")));
		} else {
			localStorage.setItem("products", JSON.stringify(products));
			setTempProducts(products);
		}
	}, [products]);

	useEffect(() => {
		const getProductsToShow = () => {
			if (!isShowAll) {
				setTempProducts((prevProducts) => prevProducts.slice(0, 12));
			}

			if (showProperty.sortByPrice) {
				setTempProducts((prevProducts) =>
					prevProducts.toSorted((a, b) => b.price - a.price)
				);
			}

			if (showProperty.sortName) {
				setTempProducts((prevProducts) =>
					prevProducts.toSorted((item1, item2) => {
						if (item1.name < item2.name) return -1;
						if (item1.name > item2.name) return 1;
						return 0;
					})
				);
			}
		};
		getProductsToShow();
	}, [showProperty, isShowAll]);

	const isShowAllProductsChange = () => {
		setIsShowAll(!isShowAll);
	};

	const setShowProps = (prop) => {
		setShowProperty((prevState) => {
			const newProp = {
				...prevState,
			};

			if (prop === "view") {
				newProp.showAs = prevState.showAs === "col-3" ? "row" : "col-3";
			}

			if (prop === "byPrice" || prop === "byName") {
				newProp.sortByPrice = !prevState.sortByPrice;
				newProp.sortByName = !prevState.sortByName;
			}

			return newProp;
		});
	};

	const clearView = () => {
		setShowProperty(showPropertyTemplate);
	};

	const isDefaultShow = () =>
		showProperty.showAs === "col-3" &&
		!showProperty.sortByPrice &&
		!showProperty.sortByName;

	const productToShow = isDefaultShow() ? products.slice(0, 12) : tempProducts;

	return (
		<section className="container my-5">
			<div className="row">
				<div className="showAll my-3 d-flex justify-content-between">
					<label style={{ cursor: "pointer" }}>
						<input
							type="checkbox"
							checked={isShowAll}
							onChange={isShowAllProductsChange}
						/>{" "}
						Show All products
					</label>

					<div className="show-toggle d-flex column-gap-3">
						<Button variant="outline-info" onClick={() => setShowProps("view")}>
							column
						</Button>

						<Button variant="outline-info" onClick={() => setShowProps("view")}>
							row
						</Button>

						<Button
							variant="outline-info"
							onClick={() => setShowProps("byPrice")}
						>
							sort by price
						</Button>

						<Button
							variant="outline-info"
							onClick={() => setShowProps("byName")}
						>
							sort by name
						</Button>
						<Button variant="success" onClick={clearView}>
							Clear view
						</Button>
					</div>
				</div>
				{productToShow.length !== 0 &&
					productToShow.map((product) => (
						<Product
							key={product.id}
							product={product}
							setCartState={setCartState}
							showAs={showProperty.showAs}
							inCart={ cart.find((element) => element.product.id === product.id)}
						/>
					))}

				{!productToShow.length && (
					<h2 className="text-center">No products found</h2>
				)}
			</div>
		</section>
	);
};

export default ProductList;
