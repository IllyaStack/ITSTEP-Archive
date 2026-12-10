export interface Category {
    idCategory: string;
    strCategory: string;
    strCategoryThumb: string;
    strCategoryDescription: string;
}


export interface Meal {
    idMeal: string;
    strMeal: string;
    strMealThumb: string;
}


export interface MealDetails {
    idMeal: string;
    strMeal: string;
    strCategory: string;
    strArea: string;
    strInstruction: string;
    strMealThumb: string;
    strYouTube: string;

    [key: `strIngredient${number}`]: string | null | undefined;
    [key: `strMeasure${number}`]: string | null | undefined;
}


export interface IngredientItem {
    ingredient: string;
    measure: string;
}