import { useState, useEffect } from 'react';
import './App.css';


const API_BASE_URL = 'http://localhost:8000';

function App() {
  // Hooks:
  const [contacts, setContacts] = useState([]);
  const [newContact, setNewContact] = useState({ name: '', email: '', phone: ''});
  const [editContact, setEditContact] = useState(null);

  // fetchContacts:
  const fetchContacts = async () =>{
      try {
          const response = await fetch(`${API_BASE_URL}/contacts`);
          if(!response.ok){
              throw new Error(`Помилка при отриманні списку контактів: ${response.status}`)
          }
          const data = await response.json();
          setContacts(data);
      }catch(error){
          console.log('Помилка при отриманні контактів: ', error.message);
      }
  };

  // onStart
  useEffect(()=>{
      fetchContacts();
  }, []);

  // handleChange:
  const handleChange = (event)=>{
    const {name, value} = event.target;
    setNewContact(prev =>({...prev,[name]:value}));
  };

  // handleCreateOrUpdateContact:
  const handleCreateOrUpdate = async (event) => {
    if(!editContact){
      //Add Contact:
      try{
        const handleCreateOrUpdate = async(event) => {

        }
      }
      catch{

      }
    }else{

    }
  }

const handleDelete = async (id)=>{
  try {
    const response=await fetch(``)
  }catch{

  }
}

  // handleEditClick:
  const handleEditClick = (contact) =>{
      setEditContact(contact);
      setNewContact({name:contact.name, email: contact.email, phone: contact.phone});
  };

  // handleCancelClick
  const handleCancelClick = () =>{
      setEditContact(null);
      setNewContact({name:'', email: '', phone: ''});
  };


  //UI
  return (
    <div className='app-container'>
      <h1>Менеджер Контактів</h1>
      <div className='contact-form-container'>
          <h2>
            {editContact?'Редагувати контакт' : 'Створити контакт'}
          </h2>
          <form className='contact-form' onSubmit={handleCreateOrUpdate}>
            <input 
                type="text" 
                name='name'
                placeholder='Ім`я контакту ...'
                value={newContact.name}
                onChange={handleChange}
                required
            />
            <input 
                type="email" 
                name='email'
                placeholder='Імейл контакту ...'
                value={newContact.email}
                onChange={handleChange}
                required
            />
            <input 
                type="text" 
                name='phone'
                placeholder='Телефон контакту ...'
                value={newContact.phone}
                onChange={handleChange}
                required
            />
            <button type='submit'>
                {editContact?'Оновити контакт' : 'Додати контакт'}
            </button>
            {
              editContact&&(
                <button type='button' className='cancel-button' onClick={handleCancelClick}>
                  Скасувати                  
                </button>
              )
            }
          </form>
      </div>
      <div className='contact-list-container'>
          <h2>Список контактів</h2> 
          {contacts.length ===0?(
            <p>Контакти на даний момент відсутні!</p>
          ):(
            <ul className='contact-list'>
                {contacts.map(contact=>(
                  <li key={contact.id} className='contact-item'>
                      <div className='contact-info'>
                        <h3>{contact.name}</h3>
                        <p>Email:{contact.email}</p>
                        <p>Telefon: {contact.phone}</p>
                      </div>
                      <div className='contact-actions'>
                          <button className='edit-button' onClick={() => handleEditClick(contact)}> 
                            Редагувати
                          </button>
                          <button className='delete-button' onClick={() => handleDelete(contact._id)}> 
                            Видалити
                          </button>
                      </div>
                  </li>
                ))}
            </ul>
          )}
      </div>
    </div>
  );
}

export default App