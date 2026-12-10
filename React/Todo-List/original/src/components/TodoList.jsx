import TodoItem from './TodoItem';

const todos = [
  {
    "id": 1,
    "title": "delectus aut autem",
    "completed": false
  },
  {
    "id": 2,
    "title": "quis ut nam facilis et officia qui",
    "completed": false
  },
  {
    "id": 3,
    "title": "fugiat veniam minus",
    "completed": false
  },
  {
    "id": 4,
    "title": "et porro tempora",
    "completed": true
  },
  {
    "id": 5,
    "title": "laboriosam mollitia et enim quasi adipisci quia provident illum",
    "completed": false
  },
  {
    "id": 6,
    "title": "qui ullam ratione quibusdam voluptatem quia omnis",
    "completed": false
  },
]

/*const tasks = [ 
  { task: 'Cras justo odio', checked: false },
  { task: 'Dapibus ac facilisis in', checked: true },
  { task: 'Morbi leo risus', checked: false },
  { task: 'Porta ac consectetur ac', checked: false },
  { task: 'Vestibulum at eros', checked: true },
  { task: 'Morbi leo risus', checked: false },
];*/

const TodoList = () => (
  <ul className="list-group mb-0">
    {todos.map((item, i) => (
      <TodoItem id={i} title={item.title} completed={item.completed}/>
    ))}
  </ul>
);

export default TodoList;
