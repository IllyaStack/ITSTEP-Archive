import { Button } from "react-bootstrap";
import { useSelector } from "react-redux";
import { useParams } from "react-router-dom";
import { useNavigate } from "react-router-dom";

export default function SingleTodo() {
  const { todoId } = useParams();
  const navigate = useNavigate();
  const { todos } = useSelector((state) => state.todos);
  const todo = todos.find((todo) => todo.id === +todoId);
  const goBack = () => {
    navigate("/todos");
  };

  return (
    <>
      {todo && (
        <>
          <h1 className="text-center">
            {todo.title} {todo.completed ? "✅" : "❌"}
          </h1>
          <p className="text-center">
            Lorem ipsum, dolor sit amet consectetur adipisicing elit. Ut
            recusandae praesentium omnis odio autem ipsa, facere dolore rem qui
            labore sed nihil quibusdam delectus modi aut iste mollitia, quis
            inventore?
          </p>
        </>
      )}
      <Button variant="danger" onClick={goBack} className="mx-auto d-block">
        Go Back
      </Button>
    </>
  );
}
