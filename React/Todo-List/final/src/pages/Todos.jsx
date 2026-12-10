import TodoList from "../components/TodoList";
import { useEffect, useState } from "react";
import EditTodo from "../components/EditTodo.jsx";
import { getLocalTodos, setTodos } from "../todoService.js";
import { useDispatch } from "react-redux";

export default function Todos() {
  const dispatch = useDispatch();
  useEffect(() => {
    const local = getLocalTodos();
    if (local) {
      setTodos(dispatch, local);
    } else {
      fetch("https://jsonplaceholder.typicode.com/todos") 
        .then((r) => r.json())
        .then((json) => json.slice(0, 10))
        .then((json) => setTodos(dispatch, json));
    }
  }, []);
  return (
    <>
      <section className="bg-primary bg-gradient">
        <EditTodo />
        <TodoList />
      </section>
    </>
  );
}
