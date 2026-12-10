import { Modal, Button } from "react-bootstrap";

const ModalWindow = ({
	headerText,
	footerText = "",
	show,
	setClosed,
	children,
}) => {
	return (
		<Modal show={show} onHide={setClosed}>
			<Modal.Header closeButton>
				<Modal.Title>{headerText}</Modal.Title>
			</Modal.Header>
			<Modal.Body>{children}</Modal.Body>
			<Modal.Footer>
				<Button variant="secondary" onClick={setClosed}>
					Close
				</Button>
			</Modal.Footer>
		</Modal>
	);
};

export default ModalWindow;
