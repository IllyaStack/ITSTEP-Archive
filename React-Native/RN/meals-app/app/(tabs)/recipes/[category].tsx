import { getMealsByCategory } from "@/api/mealDb";
import { Meal } from "@/types/MealTypes";
import { useLocalSearchParams } from "expo-router";
import { useEffect, useState } from "react";
import { ActivityIndicator } from "react-native/types_generated/index";

export default function RecipesScreen() {
    // 1
    const { category } = useLocalSearchParams<{category: string}>();

    // 2
    const [meals, setMeals] = useState<Meal[]>([]);
    const [loading, setLoading] = useState<boolean>(true);

    // 3
    const fetchMeals = async () => {
        if (category){
            const data: Meal[] = await getMealsByCategory(category);
            setMeals(data);
            setLoading(false);
        }
    }

    // 4
    useEffect(() => {
        fetchMeals();
    }, [category]);

    // 5
    const headerTitle = category ? `Рецепти: ${category}` : 'Список рецептів';

    // 6
    if (loading) {
        return (
            <View style={{
                
            }}>
                <ActivityIndicator />
                <Text>Завантаження рецептів...</Text>
            </View>
        );
    }
}