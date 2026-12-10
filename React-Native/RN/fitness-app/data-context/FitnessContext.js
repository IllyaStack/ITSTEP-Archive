import React, { useState, createContext } from 'react';

export const FitnessContext = createContext();

export default function FitnessContextProvider({ children }) {
    // Global Data:
    const [completed, setCompleted] = useState([])  // - масив вже вионних вправ
    const [calories, setCalories] = useState(0)     // - кількість спалених калорій
    const [minutes, setMinutes] = useState(0)       // - кількість витрачених хвилин
    const [workout, setWorkout] = useState(0)       // - порядковий номер тренування

    return (
        <FitnessContext.Provider value={{
            completed, setCompleted,
            calories, setCalories,
            minutes, setMinutes,
            workout, setWorkout
        }}>
            {children}
        </FitnessContext.Provider>
    )
}