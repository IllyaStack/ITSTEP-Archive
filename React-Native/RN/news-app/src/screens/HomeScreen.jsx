import React, {useState, useEffect, useCallback } from 'react'

import { 
    StyleSheet, Text, View, ImageBackground, FlatList,
    ActivityIndicator, Alert, Button
} from 'react-native';

import NewsCard from '../components/NewsCard';

const API_KEY = 'f3150fdc8d7d44138e53fc5e32bb73fe';
const API_URL = `https://newsapi.org/v2/top-headlines?country=ua&q=tesla&apiKey=${API_KEY}`;

export default function HomeScreen({navigation}) {

    // Data
    const [articles, setArticles] = useState([]);
    // ...


    // GUI:
    return (
        <ImageBackground 
            source={require('../../assets/images/nature-gori-dolina-derevya-trava-peizazh-zelenii-136836.jpeg')}
            style={styles.image}
        >
            <View>
                <Text>HomeScreen</Text> 
            </View>
        </ImageBackground>
    )
}

const styles = StyleSheet.create({
    image: {
        flex: 1,
        resizeMode: 'cover'
    }
})