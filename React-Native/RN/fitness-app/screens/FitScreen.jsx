import React, { useContext, useState } from 'react'
import { useNavigation, useRoute } from '@react-navigation/native'

import { 
  StyleSheet, Text, View, SafeAreaView, Image, Pressable,
  SafeAreaViewBase
} from 'react-native'

import { FitnessContext } from '../data-context/FitnessContext'
import HomeScreen from './HomeScreen'

export default function FitScreen() {
  // Hooks:
  const [index, setIndex] = useState(0)

  // Nav:
  const route = useRoute()
  const navigation = useNavigation()

  // Data:
  const exercises = route.params.exercises
  const currentExercise = exercises[index];

  // Context:
  const {
    completed, setCompleted,
    minutes,setMinutes,
    calories, setCalories,
    workout, setWorkout
  } = useContext(FitnessContext)

  // GUI:
  return (
    <View>
      <Image
        source={{uri: currentExercise.image}}
        style={{ width: '100%', height: 370}}
      />
      <Text style={{ margin: 'auto', marginTop:30, fontSize:24,
        fontWeight:'bold', color: 'teal'}}>
          {currentExercise.name}
      </Text>
      <Text style={{ margin: 'auto', marginTop:10, fontSize:32,
        fontWeight:'bold', color: 'red'}}>
          x{currentExercise.sets}
      </Text>
      {exercises.lenght <= index + 1 ? (
        <Pressable onPress={() => navigation.navigate('Home')} style={{
          backgroundColor: 'navy', margin: 'auto', marginTop: 30, 
          borderRadius: 10, padding: 10, width: 150
        }}>
          <Text style={{ textAlign: 'center', fontWeight: 'bold',
            color: 'white', fontSize: 16
          }}>
            ALL DONE
          </Text>
        </Pressable>
      ):(
        <Pressable onPress={() => {
          navigation.navigate('Rest')
          setCompleted([...completed, currentExercise.name])
          setWorkout(workout+1)
          setMinutes(minutes+2.5)
          setCalories(calories+120)
          setTimeout(() => {
            setIndex(index+1)
          }, 2000)
        }} style={{
          backgroundColor: 'navy', margin: 'auto', marginTop: 30, 
          borderRadius: 10, padding: 10, width: 150
        }}>
          <Text style={{ textAlign: 'center', fontWeight: 'bold',
            color: 'white', fontSize: 16
          }}>
            DONE
          </Text>
        </Pressable>
      )}
    </View>
  )
}

const styles = StyleSheet.create({})