import TodoItem from "./TodoItem.jsx";
import AddTodo from "./AddTodo.jsx";
import { useSelector } from "react-redux";

export default function TodoList() {
  const { todos } = useSelector((state) => state.todos);
  return (
    <>
      <div className="container py-5 h-100">
        <div className="row d-flex justify-content-center align-items-center h-100">
          <div className="col col-xl-10">
            <div className="card" style={{ borderRadius: "15px" }}>
              <div className="card-body p-5">
                <h1 className="mb-3">Awesome Todo List</h1>
                <AddTodo />
                <ul className="list-group mb-0">
                  {todos.map((t) => (
                    <TodoItem todo={t} key={t.id} />
                  ))}
                </ul>
              </div>
            </div>
          </div>
        </div>
      </div>
    </>
  );
}
