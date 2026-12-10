import { Button } from "react-bootstrap";
import { useNavigate } from "react-router-dom";
import { useDispatch } from "react-redux";
import { setItemToEdit } from "../todoService";
import { removeTodo, setCompleted } from "../todoService";

export default function TodoItem({ todo }) {
  console.log(todo);
  const isCompleted = todo.isCompleted;
  const dispatch = useDispatch();

  const navigate = useNavigate();
  const seeItem = () => {
    navigate(`/todo/${todo.id}`);
  };
  const complete = () => {
    setCompleted(dispatch, todo, !isCompleted);
  };
  const editItem = (event) => {
    event.stopPropagation();
    setItemToEdit(dispatch, todo);
  };
  const remove = (event) => {
    event.stopPropagation();
    removeTodo(dispatch, todo.id);
  };

  return (
    <li
      style={{ cursor: "pointer" }}
      className="list-group-item d-flex justify-content-between align-items-center border-start-0 border-top-0 border-end-0 border-bottom rounded-0 mb-2 pe-auto"
      onClick={complete}
    >
      <div
        className={
          "d-flex align-items-center " +
          (isCompleted && "text-decoration-line-through")
        }
      >
        <input
          className="form-check-input me-2"
          type="checkbox"
          value=""
          aria-label="..."
          checked={isCompleted}
          onChange={complete}
        />
        {todo.title}
      </div>
      <div>
        <Button onClick={seeItem} variant="success" className="mx">
          See
        </Button>
        <Button onClick={editItem} variant="warning" className="mx-2">
          Edit
        </Button>
        <Button variant="danger" onClick={remove}>
          Remove
        </Button>
      </div>
    </li>
  );
}
