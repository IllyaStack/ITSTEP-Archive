import { useContext, useId, useRef, useState } from "react";
import { useFormStatus } from "react-dom";
import { nanoid } from "nanoid";
//import { ProductContext } from "../context";
import { Button } from "react-bootstrap";

import { useSelector, useDispatch } from "react-redux";
import { selectorChangingProduct } from "../store/ProductSlice/selectors";

import { changeIsShow } from "../store/ModalSlice";

const SubmitBtn = () => {
	const { pending, data, action } = useFormStatus();

	return (
		<Button variant="success" type="submit" disabled={pending}>
			{pending ? "Adding..." : "Add"}
		</Button>
	);
};

function AddForm({ submitHandler }) {
	
	const dispatch = useDispatch();
	
	const nameInputRef = useRef(null);
	const priceInputRef = useRef(null);
	const paragraphInputRef = useRef(null);

	//const { changingProduct: product, modals } = useContext(ProductContext);

	const product = useSelector(selectorChangingProduct);

	const nameInputID = useId();
	const priceInputID = useId();
	const descInputID = useId();

	console.log(product);

	const formSubmitHandler = (formdata) => {
		submitHandler({
			id: product.id !== null ? product.id : nanoid(),
			name: nameInputRef.current.value,
			price: priceInputRef.current.value,
			paragraph: paragraphInputRef.current.value,
		});

		if(product === null) {
			//modals["add"].setShowModal(false);
			dispatch(changeIsShow({type: "add", isShow: false}));
		}
		else {
			//modals["edit"].setShowModal(false);
			dispatch(changeIsShow({type: "edit", isShow: false}));
			dispatch(updateChangingProduct(null));
		}


	};

	return (
		<form
			action={formSubmitHandler}
			className="container p-4 rounded shadow-sm bg-light"
		>
			<div className="mb-3">
				<label htmlFor={nameInputID} className="form-label fw-bold">
					Product name: {product?.id}
				</label>
				<input
					type="text"
					placeholder="Name"
					id={nameInputID}
					name="name"
					defaultValue={product?.name}
					ref={nameInputRef}
					className="form-control"
				/>
			</div>

			<div className="mb-3">
				<label htmlFor={priceInputID} className="form-label fw-bold">
					Price
				</label>
				<input
					type="text"
					name="price"
					placeholder="Price"
					id={priceInputID}
					ref={priceInputRef}
					className="form-control"
					defaultValue={product?.price}
				/>
			</div>

			<div className="mb-3">
				<label htmlFor={descInputID} className="form-label fw-bold">
					Description
				</label>
				<textarea
					placeholder="Description"
					name="description"
					id={descInputID}
					ref={paragraphInputRef}
					className="form-control"
					rows="4"
					style={{ resize: "none" }}
					defaultValue={product?.paragraph}
				></textarea>
			</div>

			<div className="d-grid">
				<SubmitBtn />
			</div>
		</form>
	);
}

export default AddForm;
