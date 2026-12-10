import { useId, useRef, useState } from "react";
import { useFormStatus } from "react-dom";

const SubmitBtn = () => {
	const { pending, data, action } = useFormStatus();
	console.log(data, action);

	return (
		<button type="submit" disabled={pending}>
			{pending ? "Adding..." : "Add"}
		</button>
	);
};

function AddForm() {
	// const [nameInput, setNameInput] = useState("title");
	const nameInputRef = useRef(null);

	const nameInputID = useId();
	const priceInputID = useId();
	const descInputID = useId();

	// console.log(nameInputID, priceInputID, descInputID);

	const onNameInputUncotrolledChange = (e) => {
		console.log(nameInputRef);
		console.log(nameInputRef.current);
		console.log(nameInputRef.current.value);
	};

	const formSubmitHandler = async (formdata) => {
		await new Promise((res) =>
			setTimeout(() => {
				console.log(formdata);
				res();
			}, 1000)
		);
	};

	return (
		<form action={formSubmitHandler}>
			<label htmlFor={nameInputID}>Product name</label>
			<input
				type="text"
				placeholder="Name"
				id={nameInputID}
				name="name"
				defaultValue={"title"}
				onChange={onNameInputUncotrolledChange}
				ref={nameInputRef}

				// value={nameInput}
				// onChange={(e) => setNameInput(e.target.value)}
			/>

			<input type="text" name="price" placeholder="Price" id={priceInputID} />

			<textarea
				placeholder="Description"
				name="description"
				id={descInputID}
			></textarea>

			<SubmitBtn />
		</form>
	);
}

export default AddForm;
