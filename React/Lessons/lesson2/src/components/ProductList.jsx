import { useState } from "react";
import Product from "./Product";
import Button from "react-bootstrap/Button";

const ProductList = ({ products, cartCountState }) => {
	const [isShowAll, setIsShowAll] = useState(false);
	const [showAs, setShowAs] = useState("col-3");

	const isShowAllProductsChange = () => {
		setIsShowAll(!isShowAll);
	};

	const setShowAsRow = () => {
		setShowAs("row");
	};
	const setShowAsColumn = () => {
		setShowAs("col-3");
	};

	if (!isShowAll) {
		products = products.slice(0, 12);
	}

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
						<Button variant="outline-info" onClick={setShowAsColumn}>
							column
						</Button>

						<Button variant="outline-info" onClick={setShowAsRow}>
							row
						</Button>
					</div>
				</div>
				{products.map((product, index) => (
					<Product
						key={index}
						{...product}
						cartCountState={cartCountState}
						showAs={showAs}
					/>
				))}
			</div>
		</section>
	);
};

export default ProductList;
