import { createSlice } from "@reduxjs/toolkit";

const initialState = [];

export const todoSlice = createSlice({
  name: "todo",
  initialState: { todos: [], itemToEdit: null },
  reducers: {
    addTodo: (state = initialState, action) => {
      state.todos.push(action.payload);
    },
    removeTodo: (state, action) => {
      state.todos = state.todos.filter((i) => i.id !== action.payload);
    },
    setTodos: (state, action) => {
      state.todos = action.payload;
    },
    setItemToEdit: (state, action) => {
      state.itemToEdit = action.payload;
    },
    updateTodo: (state, action) => {
      const index = state.todos.findIndex((i) => i.id === action.payload.id);
      if (index !== -1) {
        state.todos[index] = action.payload;
      }
    },
  },
});

export const { addTodo, removeTodo, setTodos, setItemToEdit, updateTodo } =
  todoSlice.actions;
export default todoSlice.reducer;
