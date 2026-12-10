import React from "react";

import {
    Image,
    TouchableOpacity
} from 'react-native';

import { Text, View } from '@/components/Themed';
import { useRouter } from "expo-router";
import { Category } from '../types/MealTypes';


interface CategoryCardProps {
    category: Category;
}


const CategoryCard: React.FC<CategoryCardProps> = ({category}) => {
    // 1
    const router = useRouter();

    // 2
    const handlePress = () => {
        //router.push(`/recipes/${category.strCategory}`); // !!!
    }

    // 3
    return(
        <TouchableOpacity>
            <Image
                source={{ uri: category.strCategoryThumb }}
                style={styles.image}
            />

            <View style={styles.cardBody}>
                <Text style={styles.cardTitle}>
                    {category.strCategory}
                </Text>

                <Text style={styles.cardText}>
                    {`${category.strCategoryDescription.slice(0, 100)}...`}
                </Text>
            </View>
        </TouchableOpacity>
    )
}
