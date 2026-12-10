import {useState, useRef} from 'react'
import axios from 'axios'

import { 
    StyleSheet, Text, View, TextInput,FlatList,TouchableOpacity, Button,
    Touchable
} from 'react-native'

const FORECAST_BASE_URL = 'https://api.weatherapi.com/v1/search.json';


export default function SearchBar({ apiKey, onCitySelect, onSearchPress }) {
    // 1
    const [city, setCity] = useState('');
    const [variants, setVariants] = useState([]);
    //const [pauseTimeout, setPauseTimeout] = useRef(null);

    // 2
    const fetchCityVariants = async (searchText) =>{
        if (!searchText || searchText.length < 3){
            setVariants([]);
            return
        }
        // ->
        try{
            const response = await axios.get(SEARCH_BASE_URL,{
                params:{
                    key: apiKey,
                    q: searchText
                }
            });
            let data = response.data
            // ->
            if (Array.isArray(data)){
                setVariants(data);
            } else{
                setVariants([]);
            }

        } catch (error){
            console.log('Помилка при отриманні варіантів підказок:', error.message);
            setVariants([]);
        }
    };

    // 3
    const handleCityChange = (text) => {
    //    setCity(text);
    //    setVariants([]);
    //    // -> 
    //    if (pauseTimeout.current) {
    //        clearTimeout(pauseTimeout.current);
    //    }  
    //    // ->
    //    pauseTimeout.current = setTimeout(() => {
            fetchCityVariants(text);
    //    }, 500);
    };

    // 4
    const handleSelectCity = (cityName) => {
        setCity(cityName);
        setVariants([]);
        onCitySelect(cityName);
    };

    // 5
    const handleSearch = () => {
        if (city.trim()){
            setVariants([]);
            onSearchPress(city);
        }
    };

    // 6
    const VariantsList = () => {
        if (!variants.length){
            return null;
        }
        return (
            <View style={styles.listContainer}>
                <FlatList
                    data={variants}
                    keyExtractor={(item) => item.id.toString()}
                    renderItem={({item}) => (
                        <TouchableOpacity 
                            style={styles.item}
                            onPress={() => handleSelectCity(item.name)}    
                        >
                            <Text style={styles.text}>
                                {item.name}, {item.country}
                            </Text>
                        </TouchableOpacity>
                    )}
                />
            </View>
        );
    };


    // JSX:
    return (
        <View style={styles.container}>
            <View style={styles.inputContainer}>
                <TextInput
                    style={styles.input}
                    placeholder='Введіть назву міста...'
                    value={city}
                    onChangeText={handleCityChange}
                    onSubmitEditing={handleSearch}
                />
                <VariantsList />
            </View>
            <Button
                title='Отримати погоду'
                onPress={handleSearch}
                color='#007AFF'
            />
        </View>
    );
}

const styles = StyleSheet.create({
    container: {
        width: '100%',
        marginBottom: 20
    },
    inputContainer: {
        width: '100',
        marginBottom: 20
    },
    input: {
        height: 50,
        borderColor: '#CCC',
        borderWidth: 1,
        borderRadius: 8,
        paddingHorizontal: 15,
        width: '100%',
        backgroundColor: '#FFF',
        zIndex: 10
    },
    listContainer: {
        position: 'absolute',
        top: 50,
        left: 0,
        right: 0,
        zIndex: 5,
        backgroundColor: '#FFF',
        borderColor: '#CCC',
        borderWidth: 1,
        borderTopWidth: 0,
        borderRadius: 8,
        maxHeight: 200,
        overflow: 'hidden'
    },
    item: {
        padding: 12,
        borderBottomWidth: 1,
        borderBottomColor: '#EEE'
    },
    text: {
        fontSize: 16,
        color: '#333'
    }
})