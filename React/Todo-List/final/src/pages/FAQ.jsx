export default function FAQ() {
  return (
    <div className="container my-5">
      <h1 className="text-center mb-4">Frequently Asked Questions</h1>
      <div className="mb-3">
        <h3>What is this Todo App?</h3>
        <p>
          This is a simple Todo App built with React. It allows you to manage
          your tasks by adding, viewing, and deleting todos.
        </p>
      </div>
      <div className="mb-3">
        <h3>How do I add a new "todo"?</h3>
        <p>
          Navigate to the "Todos" page and use the input field to add a new
          task. Once added, it will appear in your list of todos.
        </p>
      </div>
      <div className="mb-3">
        <h3>Can I mark a "todo" as completed?</h3>
        <p>
          Yes, you can mark a todo as completed by interacting with the task on
          the "Todos" page.
        </p>
      </div>
      <div className="mb-3">
        <h3>How do I delete a "todo"?</h3>
        <p>
          Each todo has a delete button. Click on it to remove the task from
          your list.
        </p>
      </div>
      <div className="mb-3">
        <h3>Where can I view the details of a "todo"?</h3>
        <p>
          Click on a specific todo to view its details on the "Single Todo"
          page.
        </p>
      </div>
    </div>
  );
}
