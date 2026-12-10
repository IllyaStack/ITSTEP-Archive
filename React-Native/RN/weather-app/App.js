import {useState} from 'react';
import axios from 'axios';

import SearchBar from './components/SearchBar';
import WeatherDisplay from './components/WeatherDisplay';

import { 
    StyleSheet, Text, View, ActivityIndicator, Alert, ScrollView 
} from 'react-native';

const API_KEY = 'd1e61f8552e84b2aa66163600252611';
const FORECAST_DAYS = 3;

export default function App() {
    // Data:
    const [weatherData, setWeatherData] = useState(null);
    const [isLoading, setIsLoading] = useState(false);

    // 1
    const fetchWeather = async (queryCity) => {
        if (!queryCity.trim()){
            Alert.alert('Помилка','Ви не ввели назву міста!');
            return;
        }

        setIsLoading(true);
        setWeatherData(null);

        try {
            const response = await axios.get(FORECAST_BASE_URL, {
                params: {
                    key: API_KEY,
                    q: queryCity.trim(),
                    days: FORECAST_DAYS,
                    lang: 'uk'
                }
            });
            const data = response.data;
            setWeatherData(data);
        } catch (error){
            console.log('Помилка при отриманні погоди:', error.message);
            let errorMessage = 'Не вдалось підключитися до сервісу.';
            Alert.alert('Помилка', error.message);
            setWeatherData(null);
        } finally{
            setIsLoading(false);
        }
    };

    return (
        <View style={styles.container}>
            <ScrollView
                contentContainerStyle={styles.scrollContent}
                keyboardShouldPersistTaps='handled'
            >
                <Text style={styles.header}>
                    Прогноз погоди 
                </Text>

                <SearchBar
                    apiKey={API_KEY}
                    onCitySelect={fetchWeather}
                    onSearchPress={fetchWeather}
                />

                {isLoading && (
                    <View style={styles.loadingContainer}>
                        <ActivityIndicator size='large' color='#007AFF'/>
                        <Text style={styles.loadingText}>
                            Завантаження...
                        </Text>
                    </View>
                )}

                {!isLoading && (
                    <WeatherDisplay weatherData={weatherData}/>
                )}
            </ScrollView>
        </View>
    );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F5F5F5',
  },
  scrollContent:{
    padding:20,
    alignItems:'center',
  },
  header: {
    fontSize: 26,
    fontWeight: 'bold',
    color: 'purple',
    marginBottom: 20,
    marginTop: 10,
    textAlign:'center',
  },
  loadingContainer:{
    marginTop: 30,
    alignItems: 'center',
  },
  loadingText:{
    marginTop:10,
    fontSize:16,
    color:'#555'
  },
});
