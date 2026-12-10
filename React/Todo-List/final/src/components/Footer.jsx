import { Button } from "react-bootstrap";
import { removeLocalTodos } from "../todoService";

export default function Footer() {
  return (
    <footer className="py-3">
      <div className="container">
        <p className="text-center f-5 fw-semibold my-0">
          &copy; 2025 TODO List
        </p>
      </div>
      <Button
        variant="danger"
        className="mx-auto d-block mt-3"
        onClick={removeLocalTodos}
      >
        remove local todos
      </Button>
    </footer>
  );
}
