import {
  setItemToEdit as setItem,
  setTodos as set,
  addTodo as addRedux,
  removeTodo as remove,
  updateTodo as update,
} from "./store/TodoSlice/index.jsx";

export const setTodos = (dispatch, todos) => {
  dispatch(set(todos));
  localStorage.setItem("todos", JSON.stringify(todos));
};
export const setItemToEdit = (dispatch, todo) => {
  dispatch(setItem(todo));
};
export const removeLocalTodos = () => {
  localStorage.removeItem("todos");
};
export const getLocalTodos = () => {
  const todos = localStorage.getItem("todos");
  if (todos) {
    return JSON.parse(todos);
  } else {
    return null;
  }
};

export const addTodo = (dispatch, todo) => {
  fetch("https://jsonplaceholder.typicode.com/todos", {
    method: "POST",
    body: JSON.stringify(todo),
    headers: {
      "Content-Type": "application/json",
    },
  })
    .then((json) => console.log("Succesfully added todo"))
    .catch((e) => console.error("Unable to add todo to the server!", e));
  const local = JSON.parse(localStorage.getItem("todos"));
  local.push(todo);
  localStorage.setItem("todos", JSON.stringify(local));
  dispatch(addRedux(todo));
};

export const removeTodo = (dispatch, id) => {
  fetch(`https://jsonplaceholder.typicode.com/todos/${id}`, {
    method: "DELETE",
  })
    .then((json) => console.log("Succesfully removed todo"))
    .catch((e) => console.error("Unable to remove todo from the server!", e));
  const local = JSON.parse(localStorage.getItem("todos"));
  const newLocal = local.filter((i) => i.id !== id);
  localStorage.setItem("todos", JSON.stringify(newLocal));
  dispatch(remove(id));
};

export const updateTodo = (dispatch, todo) => {
  fetch(`https://jsonplaceholder.typicode.com/todos/${todo.id}`, {
    method: "PATCH",
    body: JSON.stringify(todo),
    headers: {
      "Content-Type": "application/json",
    },
  })
    .then((json) => console.log("Succesfully updated todo"))
    .catch((e) => console.error("Unable to update todo on the server!", e));
  const local = JSON.parse(localStorage.getItem("todos"));
  const index = local.findIndex((i) => i.id === todo.id);
  if (index !== -1) {
    local[index] = todo;
  }
  localStorage.setItem("todos", JSON.stringify(local));
  dispatch(update(todo));
};
export const setCompleted = (dispatch, todo, value) => {
  updateTodo(dispatch, { ...todo, isCompleted: value });
};
