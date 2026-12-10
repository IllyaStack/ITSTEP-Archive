import React, { use, useState } from 'react'
import {
   
  Text, View, TextInput, Button
} from 'react-native'


export default function EditContact({ route, navigation }) {
  // 1
  const { contact } = route.params;
  const [name, setName] = useState(contact.get('name'));
  const [phone, setPhone] = useState(contact.get('phone'));

  // 2
  const saveEdit = async () => {
    try {
      contact.set('name', name)
      contact.set('phone', phone)
      await contact.save();
      alert('Контакт успішно оновлений!');
      navigation.goBack();
    } catch (err) {
      alert('Помилка редагування контакту:', err.message);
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
    <View style={{
      flex: 1,
      padding: 20
    }}>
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
          onPress={saveEdit}
        />
      </View>
    </View>
  )
}