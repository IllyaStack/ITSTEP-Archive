import React, {useState} from 'react'
import { 
  Text, View, TextInput, Button 
} from 'react-native'
import Parse from '../parseConfig'
 

export default function AddContact({ navigation }) {
  // 1
  const [name, setName] = useState('');
  const [phone, setPhone] = useState('');

  // 2
  const saveContact = async () => {
    try{
      const user = await Parse.User.currentAsync();
      const Contact = Parse.Object.extend('Contact');
      const newContact = new Contact();

      newContact.set('name', name);
      newContact.set('phone', phone);
      newContact.set('owner', user);

      await newContact.save();
      alert('Контакт успішно створено.');
      navigation.goBack();
    } catch (err){
      alert('Помилка додавання контакту: ', err.message);
    }
  };
  
  // 3
  const inputStyle = {
    borderWidth: 1,
    marginBottom: 10,
    padding: 8
  };

  // JSX
  return (
      <View style={{ flex: 1, padding: 20 }}>

          <Text>Ім'я:</Text>
          <TextInput
            value={name}
            onChangeText={setName}
            style={inputStyle}
          />
          
          <Text>Телефон:</Text>
          <TextInput
            value={phone}
            onChangeText={setPhone}
            style={inputStyle}
          />

          <View style={{marginTop:20, marginHorizontal: 50}}>
            <Button
              title='Зберегти'
              onPress={saveContact}
            />
          </View>

      </View>
  );
}