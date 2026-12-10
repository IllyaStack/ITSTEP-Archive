import React from "react";

import { NavigationContainer } from "@react-navigation/native";
import { createStackNavigator } from "@react-navigation/stack";

import 'react-native-gesture-handler';

import HomeScreen from "./src/screens/HomeScreen";
import ArticleScreen from "./src/screens/ArticleScreen";

import NewsCard from "./src/components/NewsCard";

const Stack = createStackNavigator();

export default function App() {
    return (
        <NavigationContainer>
            <Stack.Navigator
                initialRouteName="Home"
                screenOptions={{
                    headerStyle:{
                        backgroundColor: '#1e90ff'
                    },
                    headereTintColor: '#fff',
                    headerTitleStyle: {
                        fontWeight: 'bold'
                    }
                }}
            >
                <Stack.Screen
                    name='Home'
                    component={HomeScreen}
                    options={{
                        title: 'Стрічка новин (Україна)'
                    }}
                />
                <Stack.Screen
                    name='Article'
                    component={ArticleScreen}
                    options={{
                        title: 'Новина'
                    }}
                />
            </Stack.Navigator>
        </NavigationContainer>
    );
}