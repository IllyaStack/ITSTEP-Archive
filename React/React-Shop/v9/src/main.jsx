import { createRoot } from "react-dom/client";
import { createBrowserRouter, RouterProvider } from "react-router";

import App from "./App.jsx";

import "bootstrap/dist/css/bootstrap.min.css";

import Home from "./pages/Home.jsx";
import Catalog from "./pages/Catalog.jsx";
import Contacts from "./pages/Contacts.jsx";
import ErrorPage from "./pages/ErrorPage.jsx";
import { Provider } from "react-redux";
import store from "./store";
import ProductContextProvider from "./context/ProductContext.jsx";

export const routes = createBrowserRouter([
	{
		path: "/",
		element: <App />,
		children: [
			{ path: "/", element: <Home /> },
			{ path: "/catalog", element: <Catalog /> },
			{ path: "/contacts", element: <Contacts /> },
			{ path: "*", element: <ErrorPage /> },
		],
	},
]);

createRoot(document.getElementById("root")).render(
	<Provider store={store}>
		<ProductContextProvider>
			<RouterProvider router={routes} />
		</ProductContextProvider>
	</Provider>
);
