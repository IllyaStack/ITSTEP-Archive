import { useDispatch, useSelector } from "react-redux";

import { Modal, Button } from "react-bootstrap";
import { changeIsShow } from "../store/ModalSlice";
import { selectModalisShowByType } from "../store/ModalSlice/selectors";
import { updateChangingProduct } from "../store/ProductSlice";


const ModalHOC = ({ type, headerText, footerText = "", childComponent }) => {
	const ModalWindow = () => {
		const dispatch = useDispatch();
		const isShow = useSelector(selectModalisShowByType(type));

		const closeModal = () => {
			if(type === "edit") {
				dispatch(updateChangingProduct(null));
			}

			dispatch(changeIsShow({ type, isShow: false }));
		};

		return (
			<Modal show={isShow} onHide={closeModal} container={document.body}>
				<Modal.Header closeButton>
					<Modal.Title>{headerText}</Modal.Title>
				</Modal.Header>
				<Modal.Body>{childComponent}</Modal.Body>
				<Modal.Footer>
					{footerText}
					<Button variant="secondary" onClick={closeModal}>
						Close
					</Button>
				</Modal.Footer>
			</Modal>
		);
	};

	return ModalWindow;
};

export default ModalHOC;
