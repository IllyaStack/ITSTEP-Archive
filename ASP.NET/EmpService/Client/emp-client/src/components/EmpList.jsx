import { useState, useEffect } from "react";
import axios from 'axios';

import Employee from "./Employee";

export default function EmpList() {
    // 1 -> Створюємо хуки даних: 
    const[employeeList, setEmployeeList] = useState([]);
    const[dataForEdit, setDataForEdit] = useState([null]);

    // 2 -> funktion Диспетчер підключення до APS-сервера
    function getCrudApi(url='https://localhost:7112/api/Employees/'){
        return {
            getAll: () => axios.get(url),
            create: (newEmp) => axios.post(url, newEmp),
            update: (id, editEmp) => axios.put(url + id, editEmp),
            delete: (id) => axios.delete(url + id)
        };
    }

    // 3 -> funktion Для оновлення списку співробітників 
    function refreshEmpList(){
        getCrudApi().getAll()
            .then(response => {
                console.log(response.data);
                setEmployeeList(response.data);
            })
            .catch(error => {
                console.log('refreshEmpList-Error -> ', error.message);
            })
    }

    // 4 -> Функція яка визначає початкові дії
    useEffect(() => {
        refreshEmpList();
    }, []);

    // 5 -> Функція для додавання та редагування співробітника: 
    function empAddOrEdit(formData, onSuccess){
        if (formData.get('id') === '0'){
            // Створення нового співробітника
            getCrudApi().create(formData)
                .then(response => {
                    onSuccess();
                    refreshEmpList();
                    console.log(response.data);
                })
                .catch(error => {
                    console.log('empAdd-Error -> ', error.message);
                });
        }else{
            // Редагування існуючого співробітника
            getCrudApi().update(formData.get('id'), formData)
                .then(response => {
                    onSuccess();
                    refreshEmpList();
                    console.log(response.data);
                })
                .catch(error => {
                    console.log('empEdit-Error -> ', error.message);
                })
        }
    }

    // 6 -> Функція передачі даних про співробітника (from list to the form)
    function transitEmpData(data){
        setDataForEdit(data);
    }

    // 7 -> Видалення співробітника 
    function deleteEmp(event, id){
        event.stopPropagation();
        if(window.confirm('Ви підтверджуєте видалення співробітника?')){
            getCrudApi().delete(id)
                .then(response => {
                    refreshEmpList();
                    console.log(response.data);
                })
                .catch(error => {
                     console.log('deleteEmp-Error -> ', error.message);
                });
        }else{
            window.alert('Видалення співробіника відмінено!!!!!!!!:):::))::):):):):):):):::)');
        }
    }

    // 8 -> Стиль зображення співробітника 
    const imageStyle = {
        width: '230px',
        height: '230px',
        margin: 'auto',
        marginTop: '10px'
    };

    // 9 -> Функція для формування картки співробітника
    function renderEmpCard(data){
        return(
            <div className="card" onClick={() => transitEmpData(data)} style={{paddingTop: '20px'}}>
                <img className="card-img-top rounded-circle mini" src={data.imageSrc} alt="..."
                    style={imageStyle}/>
                <div className="card-body">
                    <h5>{data.employeeName}</h5>
                    <span>{data.occupation}</span>
                    <br />
                    <button className="btn btn-outline-danger delete-button" 
                        style={{
                            marginTop:'10px', marginRight: '10px'
                        }} 
                        onClick={event => {
                            deleteEmp(event, parseInt(data.id));
                        }}>
                        Видалити
                    </button>
                </div>
            </div>
        );
    }

    // 10 -> Стиль заголовку списку співробітників
    const captionStyle = {
        color: 'gray',
        textShadow: '2px 2px yellow',
        fontFamily: 'Trebuchet MS',
        fontStyle: 'italic',
        fontSize: '24pt',
        marginTop: '10px'
    };
    
    // 11 -> Стиль панелі списку співробітників 
    const panelStyle = {
        backgroundColor: 'lavender',
        border: '1px solid lightgray',
        borderRadius: '15px',
        boxShadow: '5px 5px 20px silver',
        margin: '15px 20px 30px 20px',
        padding: '20px'
    };

    // 12 -> UI:
    return (
      <main>
        <h4 style={captionStyle}>Галерея співробітників</h4>
        <div style={panelStyle} className="row">
            <div className="col-md-4">
                <Employee dataForEdit={dataForEdit} empAddOrEdit={empAddOrEdit} />
            </div>
            <div className="col-md-8">
                <table className="table table-striped table-bordered">
                    <tbody>
                        {
                            [...Array(Math.ceil(employeeList.length / 3))].map((emp, index) =>(
                                <tr key={index}>
                                    <td>
                                        {renderEmpCard(employeeList[3*index])}
                                    </td>
                                    <td>
                                        {employeeList[3 * index + 1] ? renderEmpCard(employeeList[3*index+1]) : null}
                                    </td>
                                    <td>
                                        {employeeList[3 * index + 2] ? renderEmpCard(employeeList[3*index+2]) : null}
                                    </td>
                                </tr>
                            ))
                        }
                    </tbody>
                </table>
            </div>
        </div>
        <br />
      </main>
    )
  }