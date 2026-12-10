import { Button } from "react-bootstrap";
import { useNavigate } from "react-router-dom";

export default function Home() {
  const navigate = useNavigate();

  const handleButtonClick = () => navigate("./todos");

  return (
    <section className="bg-primary bg-gradient">
      <div
        className="container"
        style={{ height: "100vh", paddingTop: "200px" }}
      >
        <h1 className="text-white">Welcome to the Todo App</h1>
        <p className="text-white">
          This is a simple todo app built with React.
        </p>
        <p className="text-white">Click on the Todos link to see your todos.</p>
        <Button variant="success" size="lg" onClick={handleButtonClick}>
          My Todos
        </Button>
      </div>
    </section>
  );
}
