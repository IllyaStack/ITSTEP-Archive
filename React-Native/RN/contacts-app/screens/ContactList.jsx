import React, { useState, useEffect } from 'react'
import { Text, View, Button, FlatList, TouchableOpacity } from 'react-native'
import Parse from '../parseConfig';


export default function ContactList({ navigation }) {
  // 1. State variable for contacts
  const [contacts, setContacts] = useState([]);

  // 2. Load contacts on component mount
  const loadContacts = async() => {
    try {
      const user = await Parse.User.currentAsync();
    
      // -- Uncomment to enable authentication check
      // // 2.1 Check if user is logged in
      // if (!user) {
      //   navigation.replace('Login');
      //   return;
      // }
      // --

      // 2.2 Fetch contacts from Parse Server
      const query = new Parse.Query("Contact");
      query.equalTo("owner", user);

      // 2.3 Find contacts for the current user
      const results = await query.find();
      setContacts(results);
    } catch (error) {
        console.error("Error loading contacts: ", error.message);
    }
  };

  // 3. Delete contact function
  const handleDelete = async (contact) => {
    try {
      let result = confirm('Ви впевнені?');
      if (result === true){
        await contact.destroy();
        alert("Contact deleted successfully");

        // Refresh the contact list after deletion
        loadContacts();
      }
    } catch (error) {
      console.error("Error deleting contact: ", error.message);
    }
  };

  // 4
  useEffect(() => {
    const unsubscribe = navigation.addListener('focus', loadContacts);
    return unsubscribe; 
  }, [navigation]);

  // 5
  return (
    <View style={{ flex: 1, padding: 20 }}>
      <View style={{ marginTop:10, marginHorizontal: 50 }}>
        <Button
            title='Додати новий контакт'
            onPress={() => navigation.navigate('AddContact')}
        />
      </View>
      <View>
        <FlatList
          data={contacts}
          keyExtractor={(item)=>item.id}
          renderItem={({ item }) => (
              <TouchableOpacity
                  style={{
                      padding:15,
                      borderBottomWidth: 1,
                      borderBlockColor: '#ccc',
                      flexDirection: 'row',
                      justifyContent: 'space-between'
                  }}
                  onPress={() => 
                      navigation.navigate('EditContact', {contact: item})
                  }
              >
                  <Text>
                      {item.get('name')} ({item.get('phone')})
                  </Text>
                  <Button
                      title='Видалити'
                      onPress={() => deleteContact(item)}
                  />
              </TouchableOpacity>
          )}
        />
      </View>
    </View>
  )
}
