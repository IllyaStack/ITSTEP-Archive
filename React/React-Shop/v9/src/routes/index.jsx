import { Route, Routes } from "react-router";

import Home from "../pages/Home";
import Catalog from "../pages/Catalog";
import Contacts from "../pages/Contacts";
import ErrorPage from "../pages/ErrorPage";

const AppRoutes = () => {
	return (
		<Routes>
			<Route path="/" element={<Home />} />
			<Route path="/catalog" element={<Catalog />} />
			<Route path="/contacts" element={<Contacts />} />
			<Route path="*" element={<ErrorPage />} />
		</Routes>
	);
};

export default AppRoutes;
