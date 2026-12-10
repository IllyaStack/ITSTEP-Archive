import React from 'react'
import { NavigationContainer } from '@react-navigation/native'
import { createNativeStackNavigator } from '@react-navigation/native-stack'

import FitScreen from '../screens/FitScreen'
import HomeScreen from '../screens/HomeScreen'
import RestScreen from '../screens/RestScreen'
import WorkoutScreen from '../screens/WorkoutScreen'


export default function StackNavigator() {
    // 1
    const Stack = createNativeStackNavigator();

    // GUI:
    return (
        <NavigationContainer>
            <Stack.Navigator>
                <Stack.Screen name='Home' component={HomeScreen} options={{ headerShown: false }} />
                <Stack.Screen name='Rest' component={RestScreen} options={{ headerShown: false }} />
                <Stack.Screen name='Fit' component={FitScreen} options={{ headerShown: false }} />
                <Stack.Screen name='Workout' component={WorkoutScreen} options={{ headerShown: false }} />
            </Stack.Navigator>
        </NavigationContainer>
    )
}