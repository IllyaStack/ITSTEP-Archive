import { NavLink } from "react-router";

import "./header.css";
import { Button } from "react-bootstrap";
import { useDispatch, useSelector } from "react-redux";
import { selectorCart } from "../../store/CartSlice/selectors";
import { changeIsShow } from "../../store/ModalSlice";

const Header = () => {

	const dispatch = useDispatch();
	

	const cart = useSelector(selectorCart);

	const addNewProductHandler = () => {
		//modals.add.setShowModal(true);
		dispatch(changeIsShow({ type: "add", isShow: true }));
	};

	function showCartHandler() {
		if (cart.length !== 0) {
			// modals.cart.setShowModal(true);
			dispatch(changeIsShow({ type: "cart", isShow: true }));
		}
	}

	return (
		<header className="bg-dark text-white p-3">
			<div className="container d-flex justify-content-between align-items-center gap-4 ">
				<h1 className="m-0">Shop Name</h1>
				<nav>
					<ul className="nav">
						<li className="nav-item">
							<NavLink to={"/"} className="nav-link text-white">
								Головна
							</NavLink>
						</li>
						<li className="nav-item">
							<NavLink to="/catalog" className="nav-link text-white">
								Каталог
							</NavLink>
						</li>
						<li className="nav-item">
							<NavLink to="/contacts" className="nav-link text-white">
								Контакти
							</NavLink>
						</li>
					</ul>
				</nav>
				<a
					href="#"
					className="text-white ms-auto"
					onMouseOver={showCartHandler}
				>
					🛒 {cart.length === 0 ? null : cart.length}
				</a>

				<Button onClick={addNewProductHandler}>Add new product</Button>
			</div>
		</header>
	);
};

export default Header;
