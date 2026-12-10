import React, {useState} from 'react';
import { 
  View, Text, TextInput, Button, Alert, StyleSheet
} from 'react-native';
import Parse from '../parseConfig';


export default function RegisterScreen({ navigation }) {
  // 1
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');

  // 2
  const register = async () => {
      try {
        const user = new Parse.User();
        user.set('username',username);
        user.set('password', password);

        await user.signUp();
        alert('Реєстрація успішна!');
        //navigation.navigate('Contacts');
      } catch (err) {
        setError(err.message);
      }
  };

  // 3:
  return (
    <View style={styles.container}>
      <TextInput 
        placeholder='Ім`я користувача...'
        value={username}
        onChangeText={setUsername}
        style={styles.input}
      />
      <TextInput 
        placeholder='Пароль користувача...'
        secureTextEntry
        value={password}
        onChangeText={setPassword}
        style={styles.input}
      />
      <View style={styles.separator}></View>
      <View style={styles.login_button}>
        <Button
          title='Зареєструватися'
          onPress={register}
        />
      </View>
      <View>
        <Text style={styles.or}>АБО</Text>
      </View>
      <View style={styles.register_button}>
        <Button
          title='Увійти'
          onPress={() => { navigation.navigate('Login'); }}
        />
      </View>
      {
        error ? <Text style={styles.error}>{error}</Text> : null
      }
    </View>
  );
}

const styles = StyleSheet.create({
  container: { padding: 20 },
  input: {marginBottom: 10, borderBottomWidth: 1, padding: 8},
  error: {color:'red', marginTop: 10},
  login_button: {marginHorizontal: 50},
  register_button: {marginHorizontal: 50, marginTop: 10},
  separator: { height: 20 },
  or: {color:'red',textAlign: 'center',marginTop: 10, fontWeight:'bold'},
});