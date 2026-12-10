import Button from "react-bootstrap/Button";
import Alert from "react-bootstrap/Alert";

import { useContext } from "react";
import { ProductContext } from "../context";
import { changeIsShow } from "../store/ModalSlice";

import { useDispatch, useSelector } from "react-redux";
import { addToCart } from "../store/CartSlice";
import { selectorProductById } from "../store/CartSlice/selectors";
import { updateChangingProduct } from "../store/ProductSlice";

const Product = ({ product, showAs, cryptokey }) => {
	const dispatch = useDispatch();

	const inCart = useSelector(selectorProductById(product.id));
	let showClass = "col-lg-4 col-md-6 col-sm-6";

	if (showAs === "col-3") {
		showClass = "col-lg-4 col-md-6 col-sm-6";
	}
	if (showAs === "row") {
		showClass = "col-12";
	}

	const onChangeBtnClick = () => {
		dispatch(changeIsShow({ type: "edit", isShow: true }));
		dispatch(updateChangingProduct(product.id));
	};

	const onClickAddButton = () => {
		dispatch(addToCart({ product, count: 1 }));
	};

	return (
		<div className={`${showClass}  mb-4`} data-unickey={cryptokey}>
			<div className="card p-3" data-id={product.id}>
				<h5>{product.name}</h5>

				<p>{product.description.slice(0, 120) + "..."}</p>
				<strong>${product.price}</strong>

				{inCart ? (
					<Alert className="mt-4" variant={"danger"}>
						Product already in cart
					</Alert>
				) : (
					<Button className="mt-4" variant="success" onClick={onClickAddButton}>
						Add to cart
					</Button>
				)}

				<div className="d-flex my-2 justify-content-end gap-3">
					<Button onClick={onChangeBtnClick}>Change</Button>

					<Button variant="danger" onClick={() => {}}>
						Delete
					</Button>
				</div>
			</div>
		</div>
	);
};

export default Product;
