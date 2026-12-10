import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import App from "./App.jsx";
import { createBrowserRouter } from "react-router-dom";
import SingleTodo from "./pages/SingleTodo.jsx";
import Todos from "./pages/Todos.jsx";
import Home from "./pages/Home.jsx";
import { RouterProvider } from "react-router-dom";
import FAQ from "./pages/FAQ.jsx";
import { Provider } from "react-redux";
import { store } from "./store";

export const routes = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    children: [
      { path: "/", element: <Home /> },
      { path: "todos", element: <Todos /> },
      {
        path: "/todo/:todoId",
        element: <SingleTodo />,
      },
      { path: "/faq", element: <FAQ /> },
    ],
  },
]);

createRoot(document.getElementById("root")).render(
  <StrictMode>
    <Provider store={store}>
      <RouterProvider router={routes} />
    </Provider>
  </StrictMode>
);
