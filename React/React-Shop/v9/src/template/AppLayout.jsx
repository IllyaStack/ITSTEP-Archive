import Header from "../components/Header";
import { Outlet } from "react-router";
import Footer from "../components/Footer";
import Modals from "./Modals"

const AppLayout = () => {
	return (
		<>
			<Header />
			{/* <AppRoutes /> */}
			<Outlet />
			<Modals/>
			<Footer />
		</>
	);
};

export default AppLayout;
