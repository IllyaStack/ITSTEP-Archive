const Header = ({ cart, setShowCart }) => (
	<header className="bg-dark text-white p-3">
		<div className="container d-flex justify-content-between align-items-center">
			<h1 className="m-0">Shop Name</h1>
			<nav>
				<ul className="nav">
					<li className="nav-item">
						<a href="#" className="nav-link text-white">
							Головна
						</a>
					</li>
					<li className="nav-item">
						<a href="#" className="nav-link text-white">
							Каталог
						</a>
					</li>
					<li className="nav-item">
						<a href="#" className="nav-link text-white">
							Контакти
						</a>
					</li>
				</ul>
			</nav>
			<a href="#" className="text-white" onMouseOver={setShowCart}>
				🛒 {cart.length === 0 ? null : cart.length}
			</a>
		</div>
	</header>
);

export default Header;
