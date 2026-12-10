import { useDispatch, useSelector } from "react-redux";
import { addTodo } from "../todoService";

export default function AddTodo() {
  const { todos } = useSelector((state) => state.todos);
  const dispatch = useDispatch();
  const add = (event) => {
    event.preventDefault();
    const form = event.target;
    const data = new FormData(form);
    const title = data.get("title");
    if (title == "") return;
    const last = todos[todos.length - 1];
    const id = last ? last.id + 1 : 1;
    addTodo(dispatch, {
      id,
      title,
      isCompleted: false,
    });
  };
  return (
    <form
      className="d-flex justify-content-center align-items-end mb-4"
      onSubmit={add}
    >
      <div data-mdb-input-init className="form-outline flex-fill">
        <label className="form-label" htmlFor="form3">
          What's your tasks?
        </label>
        <input
          type="text"
          id="form3"
          className="form-control form-control-lg"
          name="title"
        />
      </div>
      <button
        type="submit"
        data-mdb-button-init
        data-mdb-ripple-init
        className="btn btn-primary btn-lg ms-2"
      >
        Add Task
      </button>
    </form>
  );
}
