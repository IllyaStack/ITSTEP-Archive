import { NavLink } from "react-router-dom";
import { useNavigate } from "react-router-dom";

function Header() {
  const navigate = useNavigate();

  const handleButtonClick = () => navigate("/");
  return (
    <header className="bg-dark text-white">
      <div className="container d-flex justify-content-between align-items-center gap-4">
        <h1
          className="navbar-brand fw-bold"
          style={{ cursor: "pointer" }}
          onClick={handleButtonClick}
        >
          TODO List
        </h1>
        <nav className="navbar">
          <ul className="nav">
            <li className="nav-item">
              <NavLink to={"/"} className="nav-link text-white">
                Home Page
              </NavLink>
            </li>
            <li className="nav-item">
              <NavLink to={"/todos"} className="nav-link text-white">
                My "Todos"
              </NavLink>
            </li>
            <li className="nav-item">
              <NavLink to={"/faq"} className="nav-link text-white">
                FAQ
              </NavLink>
            </li>
          </ul>
        </nav>
      </div>
    </header>
  );
}

export default Header;
