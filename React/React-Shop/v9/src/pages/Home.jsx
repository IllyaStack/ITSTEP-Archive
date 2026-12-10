import { useDispatch, useSelector } from "react-redux";
import {
	selectorProducts,
	selectorProductsLoadStatus,
} from "../store/ProductSlice/selectors";
import { useEffect } from "react";
import { fetchProducts } from "../store/ProductSlice";
import Product from "../components/Product";
import { useFetchProductsQuery } from "../store/api";

const Home = () => {
	// const products = useSelector(selectorProducts);
	// const dispatch = useDispatch();

	// const productsLoadStatus = useSelector(selectorProductsLoadStatus);
	const { status, isLoading, isError, error, data } = useFetchProductsQuery();

	console.log(`status: ${status}`);
	console.log(`isLoading: ${isLoading}`);
	console.log(`isError: ${isError}`);
	console.log(`error: ${error}`);
	console.log(`data: `, data);
	console.log();

	// useEffect(() => {
	// dispatch(fetchProducts());
	// }, []);

	function generateRundomProducts() {
		let randomProducts = [];

		for (var i = 0; i < 10; i++) {
			randomProducts.push(data[Math.floor(Math.random() * data.length)]);
		}

		return randomProducts;
	}

	return (
		<div className="container">
			<h1 className="text-center">Home</h1>
			<section>
				<h2 className="text-center">Top products</h2>

				{isError && (
					<>
						<h2 className="text-center">Failed to load products</h2>
						<p>{error}</p>
					</>
				)}

				{isLoading && <h2 className="text-center">Loading...</h2>}
				<div className="row">
					{data &&
						data.length > 0 &&
						generateRundomProducts().map((product) => (
							<Product
								key={crypto.randomUUID()}
								product={product}
								showAs={"col-3"}
								cryptokey={crypto.randomUUID()}
							/>
						))}
				</div>
			</section>

			<section>
				<h2 className="text-center">Seles products</h2>
			</section>
		</div>
	);
};

export default Home;
