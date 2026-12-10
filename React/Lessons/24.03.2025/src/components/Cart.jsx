import Button from "react-bootstrap/Button";
import Modal from "react-bootstrap/Modal";
import Table from "react-bootstrap/Table";

export default function Cart({ show, cart, setClosed }) {
	return (
		<Modal show={show} onHide={setClosed}>
			<Modal.Header closeButton>
				<Modal.Title>Cart</Modal.Title>
			</Modal.Header>
			<Modal.Body>
				<Table striped bordered hover variant="dark">
					<thead>
						<tr>
							<th>#</th>
							<th>Name</th>
							<th>Price</th>
							<th>Count</th>
						</tr>
					</thead>
					<tbody>
						{cart.map((e, i) => (
							<tr>
								<td>{i + 1}</td>
								<td>{e.product.name}</td>
								<td>{e.product.price}</td>
								<td><Button onClick={() => {e.count--;}} >-</Button>{e.count}<Button onClick={() => {e.count++;}}>+</Button></td>
							</tr>
						))}
					</tbody>
				</Table>
			</Modal.Body>
			<Modal.Footer>
				<Button variant="secondary" onClick={setClosed}>
					Close
				</Button>
			</Modal.Footer>
		</Modal>
	);
}
