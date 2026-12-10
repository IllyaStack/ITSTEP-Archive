import { useState, useEffect } from "react";

export default function Employee(props) {
    // 1. Створюємо посилання на зображення за замовчуванням: 
    const defaultImage = '/img/profile2.png';
    
    // 2. Створюємо об'єкт для ініціалізації даних співробітника:
    const defaultEmployee = {
      id: 0,
      employeeName: '',
      employeeOccupation: '',
      imageName: '',
      imageFile: null,
      imageSrc: defaultImage
    };

    // 3. Розпаковуємо транзитні параметри:     
    const {dataForEdit, empAddOrEdit} = props;

    // 4. Створюємо хуки для збереження даних співробітника та помилок: 
    const [empParams, setEmpParams] = useState(defaultEmployee);
    const [errors, setErrors] = useState({});

    // 5. Визначаємо початкові дії:
    useEffect(() => {
        if(dataForEdit != null){
            setEmpParams(dataForEdit);
        }
    }, [dataForEdit]);
    
    // 6. Створюємо функцію для стеження за змінами даних: 
    function handleInputChange(event){
        const{name,value} = event.target;
        setEmpParams({
              ...empParams,
              [name]: value
        });
    }

    // 7. Функція для формування зображення співробітника: 
    function showPreview(event){
        if(event.target.files && event.target.files[0])
        {
            let imageFile = event.target.files[0];
            const reader = new FileReader();
            // ->
            reader.onload = file => {
                setEmpParams({
                    ...empParams,
                    imageFile: imageFile,
                    imageSrc: file.target.result
                });
            };
            reader.readAsDataURL(imageFile);
        }else{
            setEmpParams({
                ...empParams,
                imageFile: null,
                imageSrc: defaultImage
            });
        }
    }

    // 8. Функція базової валідації даних форми: 
    function validate(){
        let temp = {};
        temp.employeeName = empParams.employeeName === '' ? false : true;
        temp.imageSrc = empParams.imageSrc === defaultImage ? false : true;
        setErrors(temp);
        return Object.values(temp).every(x =>x === true);
    }

    // 9. Функція очистки полів форми:
    function resetForm(){
        setEmpParams(defaultEmployee);
        document.getElementById('image-uploader').value = null;
        setErrors({});
    }

    // 10. Обробник події click на кнопці Submit
    function handleFormSubmit(event)
    {
        event.preventDefault();
        if (validate()){
            const formData = new FormData();
            formData.append('id', empParams.id);
            formData.append('employeeName', empParams.employeeName);
            formData.append('employeeOccupation', empParams.employeeOccupation);
            formData.append('imageName', empParams.imageName);
            formData.append('imageFile', empParams.imageFile);
            empAddOrEdit(formData, resetForm);
        }else{
            alert('Не всі дані форми є валідними!');
        }
    }

    // 11. Функція активації класу помилок: 
    function applyErrorClass(field){
        return (field in errors && errors[field] === false) ? 'incorrect-data' : '';
    }

    // 12. UI:
    return (
      <div className='Employee'>
          <div className='container'>
            <p className="lead">
                Форма співробітника
            </p>
          </div>
          <form autoComplete="off" noValidate onSubmit={handleFormSubmit}>
                <div className="card">
                    <img src={empParams.imageSrc} className="card-img-top" alt="..." />
                    <div className="card-body">
                        <div className="form-group mb-2">
                            <input type="file" accept="image/*" id="image-uploader" onChange={showPreview}
                                className={'form-control-file ' + applyErrorClass('imageSrc')} />
                        </div>
                        <div className="form-group mb-2">
                            <input type="text" name="employeeName" onChange={handleInputChange}
                                className={'form-control ' + applyErrorClass('employeeName')} 
                                value={empParams.employeeName} placeholder="Введіть ім'я співробітника"/>
                        </div>
                        <div className="form-group mb-2">
                            <input type="text" name="employeeOccupation" onChange={handleInputChange}
                                className={'form-control ' + applyErrorClass('employeeOccupation')} 
                                value={empParams.employeeOccupation} placeholder="Введіть посаду співробітника"/>
                        </div>
                        <div className="form-group mb-2 text-center">
                            <button type="submit" className="btn btn-success mt-4 mb-3"
                                style={{width: '120px'}}>
                                Відправити
                            </button>
                            <span>&nbsp;</span>
                            <button type="reset" className="btn btn-danger mt-4 mb-3" onClick={resetForm}
                                style={{width: '120px'}}>
                                Очистити
                            </button>
                        </div>
                    </div>
                </div>
          </form>
      </div>
    )
}