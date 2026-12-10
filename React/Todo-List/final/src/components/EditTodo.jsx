import Button from "react-bootstrap/Button";
import Modal from "react-bootstrap/Modal";
import Form from "react-bootstrap/Form";
import { useDispatch, useSelector } from "react-redux";
import { setItemToEdit } from "../todoService";
import { updateTodo } from "../todoService";

export default function EditTodo() {
  const { itemToEdit } = useSelector((state) => state.todos);
  const dispatch = useDispatch();
  const onFormSubmit = (event) => {
    event.preventDefault();
    const form = event.target;
    const data = new FormData(form);
    const newTitle = data.get("newTaskTitle");
    const item = { ...itemToEdit, title: newTitle };
    updateTodo(dispatch, item);
    setItemToEdit(dispatch, null);
  };
  const close = () => setItemToEdit(dispatch, null);

  return (
    <>
      {itemToEdit && (
        <Modal centered show={itemToEdit} onHide={close}>
          <Modal.Header closeButton>  
            <Modal.Title id="contained-modal-title-vcenter">
              Modify Task
            </Modal.Title>
          </Modal.Header>
          <Form onSubmit={onFormSubmit}>
            <Modal.Body>
              <Form.Group className="mb-3" controlId="newTaskTitle">
                <Form.Label>Tasks Title:</Form.Label>
                <Form.Control
                  type="text"
                  placeholder="Modify task title"
                  defaultValue={itemToEdit.title}
                  name="newTaskTitle"
                />
              </Form.Group>
            </Modal.Body>
            <Modal.Footer>
              <Button variant="danger" onClick={close}>
                Close
              </Button>
              <Button variant="primary" type="submit">
                Save
              </Button>
            </Modal.Footer>
          </Form>
        </Modal>
      )}
    </>
  );
}
