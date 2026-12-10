import axios from "axios";
import { Category, Meal, MealDetails } from '../types/MealTypes';


const API_URL = 'www.themealdb.com/api/json/v1/1';


export const getCategories = async (): Promise<Category[]> => {
    try {
        const response = await axios.get<{categories: Category[]}>(
            `${API_URL}/categories.php`
        );
        return response.data.categories || [];
    } catch (error) {
        console.error('Помилка під час отримання списку категорій:', error);
        return [];
    }
};


export const getMealsByCategory = async (category: String): Promise<Meal[]> => {
    try {
        const response = await axios.get<{meals:Meal[] | null}>(
            `${API_URL}/filter.php?c=${category}`
        );
        return response.data.meals || []; 
    } catch (error) {
        console.error('Помилка під час отримання страв за категорією:', error);
        return [];
    }
};


export const getMealsDetailsById = async (id: Number): Promise<MealDetails | null> => {
    try {
        const response = await axios.get<{mealDetails:MealDetails | null}>(
            `${API_URL}/lookup.php?i=${id}`
        );
        return response.data.mealDetails || null; 
    } catch (error) {
        console.error('Помилка під час отримання деталей страви за ID:', error);
        return null;
    }
};


export const searchMeals = async (query: string): Promise<Meal[]> {
    try {
        const response = await axios.get<{ meals:Meal[] | null }>(
            `${API_URL}/search.php?s=${query}`
        );
        return response.data.meals || [];
    } catch (error){
        console.error(`Помилка під час пошуку страв:`, error);
        return [];
    }
}


export const getRandomMeal = async (): Promise<MealDetails | null> => {
    try {
        const response = await axios.get<{ mealDetails:MealDetails | null }>(
            `${API_URL}/random.php`
        );
        return response.data.mealDetails || null;
    } catch (error){
        console.error(`Помилка під час пошуку страв:`, error);
        return null;
    }
}
