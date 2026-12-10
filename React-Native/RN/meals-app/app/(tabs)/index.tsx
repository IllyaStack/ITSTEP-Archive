import React, { useEffect, useState } from 'react';
import { FlatList, StyleSheet } from 'react-native';

import { Text, View } from '@/components/Themed';

import { getCategories } from '@/api/mealDb';
import CategoryCard from '@/components/CategoryCard';

import { Category } from '@/types/MealTypes';


export default function TabOneScreen() {
    // 1:
    const [categories, setCategories] = useState<Category[]>([]);
    const [loading, setLoading] = useState<boolean>(true);

    // 2:
    const fetchCategories = async() =>{
        const data: Category[] = await getCategories();
        setCategories(data);
        setLoading(false);
        return [];
    }

    // 3:
    useEffect(()=>{
        fetchCategories()
    },[]);

    // 5:
    return (
        <View style={styles.container}>
            <Text style={styles.title}>Tab One</Text>
            <View style={styles.separator} lightColor="#eee" darkColor="rgba(255,255,255,0.1)" />
            <FlatList
                data={categories}
                keyExtractor={(item) => item.idCategory}
                renderItem={({item}) => <CategoryCard category={item} />}
                numColumns={2}
                contentContainerStyle={styles.listContainer}
            />
        </View>
    );
}


const styles = StyleSheet.create({
    container: {
        flex: 1,
        alignItems: 'center',
        justifyContent: 'center',
    },
    title: {
        fontSize: 20,
        fontWeight: 'bold',
        color: 'purple',
        marginTop: 10
    },
    separator: {
        marginVertical: 30,
        height: 1,
        width: '80%',
    },
});
