import Button from "react-bootstrap/Button";
import Alert from "react-bootstrap/Alert";
import { useState } from "react";

const Product = ({ name, price, paragraph, cartCountState, showAs }) => {
	const { cartCount, setCartCount } = cartCountState;

	const [inCart, setInCart] = useState(false);

	console.log(showAs);
	let showClass = "col-md-4 col-sm-6";

	if (showAs === "col-3") {
		showClass = "col-md-4 col-sm-6";
	}
	if (showAs === "row") {
		showClass = "col-md-12 col-sm-12";
	}

	return (
		<div className={`${showClass}  mb-4`}>
			<div className="card p-3">
				<h5>{name}</h5>
				<p>{paragraph.slice(0, 120) + "..."}</p>
				<strong>${price}</strong>

				{inCart ? (
					<Alert className="mt-4" variant={"danger"}>
						Product already in cart
					</Alert>
				) : (
					<Button
						className="mt-4"
						variant="success"
						onClick={() => {
							setCartCount(cartCount + 1);
							setInCart(true);
						}}
					>
						Add to cart
					</Button>
				)}
			</div>
		</div>
	);
};

export default Product;
