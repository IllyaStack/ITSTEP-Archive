import React from 'react';

import FontAwesome from '@expo/vector-icons/FontAwesome';
import { Tabs } from 'expo-router';

import { useClientOnlyValue } from '@/components/useClientOnlyValue';
import { useColorScheme } from '@/components/useColorScheme';
import Colors from '@/constants/Colors';
import { Ionicons } from '@expo/vector-icons';


// You can explore the built-in icon families and icons on the web at https://icons.expo.fyi/
function TabBarIcon(props: {
  name: React.ComponentProps<typeof FontAwesome>['name'];
  color: string;
}) {
  return <FontAwesome size={28} style={{ marginBottom: -3 }} {...props} />;
}


const PrimaryColor = '#0d6efd';
const BackgroundColor = '#f8f9fa';


export default function TabLayout() {
    const colorScheme = useColorScheme();

    return (
        <Tabs
            screenOptions={{
                tabBarActiveTintColor: Colors[colorScheme ?? 'light'].tint,
                tabBarInactiveTintColor: '#6c757d',
                tabBarStyle: {
                    backgroundColor: '#fff',
                    borderTopColor: '#dee2e6'
                },
                headerShown: useClientOnlyValue(false, true),
                headerStyle: {
                    backgroundColor: BackgroundColor
                }
            }}>

            <Tabs.Screen
                name="index"
                options={{
                    title: 'Категоріїї',
                    tabBarIcon: ({ color }) => (
                        <Ionicons name='fast-food-outline' size={24} color={color}/>
                    ),
                    headerTitle: 'Книга рецептів'
                }}
            />

            <Tabs.Screen
                name="search"
                options={{
                    title: 'Пошук',
                    tabBarIcon: ({ color }) => (
                        <Ionicons name='search-outline' size={24} color={color}/>
                    ),
                    headerTitle: 'Пошук рецептів'
                }}
            />

            <Tabs.Screen
                name="random"
                options={{
                    title: 'Випадковий',
                    tabBarIcon: ({ color }) => (
                        <Ionicons name='dice-outline' size={24} color={color}/>
                    ),
                    headerTitle: 'Випадковий рецепт'
                }}
            />

        </Tabs>
    );
}
