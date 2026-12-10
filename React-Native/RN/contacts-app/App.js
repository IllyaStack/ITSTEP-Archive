import React from 'react';
import { NavigationContainer } from '@react-navigation/native';
import { createStackNavigator } from '@react-navigation/stack';

import LoginScreen from './screens/LoginScreen';
import ContactList from './screens/ContactList';
import AddContact from './screens/AddContact';
import EditContact from './screens/EditContact';
import RegisterScreen from './screens/RegisterScreen';


const Stack = createStackNavigator();


export default function App() {
    return (
        <NavigationContainer>
            <Stack.Navigator>
                <Stack.Screen name='Login' component={LoginScreen} options={{ title: 'Авторизація' }} />
                <Stack.Screen name='Contacts' component={ContactList} options={{ title: 'Мої Контакти' }} />
                <Stack.Screen name='AddContact' component={AddContact} options={{ title: 'Додати контакт' }} />
                <Stack.Screen name='EditContact' component={EditContact} options={{ title: 'Редагувати контакт' }} />
                <Stack.Screen name='Registration' component={RegisterScreen} options={{ title: 'Реєстрація' }} />
            </Stack.Navigator>
        </NavigationContainer>
    );
}
