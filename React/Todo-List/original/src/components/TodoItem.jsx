import Button from 'react-bootstrap/Button';
import EditWindow from "./TodoEdit";
import { useState } from 'react';

const TodoItem = ({ id, title, completed}) => {
	const [showEdit, setShowEdit] = useState(false);

	return (
	<li className="list-group-item d-flex justify-content-between align-items-center border-start-0 border-top-0 border-end-0 border-bottom rounded-0 mb-2">
	  <div className="d-flex align-items-center" id={id}>
		<input className="form-check-input me-2" type="checkbox" defaultChecked={completed} />
		{completed ? <s>{title}</s> : title}
		<EditWindow
				show={showEdit}
				setClosed={() => setShowEdit(false)}
			/>
		<Button className="mx-4" onClick={()=>{setShowEdit(true)}}>
          Edit
        </Button>
	  </div>
	  <a href="#!" title="Remove item">
		<i className="fas fa-times text-primary"></i>
	  </a>
	</li>
	);
};
  
  export default TodoItem;