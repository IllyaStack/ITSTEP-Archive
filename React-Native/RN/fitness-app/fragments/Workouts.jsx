import React from 'react'
import { useNavigation } from '@react-navigation/native'

import { 
  StyleSheet, Text, View, Image, Pressable
} from 'react-native'

import fitness from '../data-source/fitness'
import { MaterialCommunityIcons } from '@expo/vector-icons'


export default function Workouts() {
  // Data:
  const fitnessData = fitness;

  // Nav:
  const navigation = useNavigation();

  // GUI
  return (
    <View>
      {
        fitnessData.map((item, index) => (
          <Pressable
             key={index}
             style={{
                alignItems: 'center',
                justifyContent: 'center',
                margin: 10
             }}
             onPress={() => navigation.navigate('Workout',{
                id: item.id,
                image: item.image,
                exercises: item.exercises
             })}
          >
            <Image 
              style={{
                width: '95%',
                height: 140,
                borderRadius: 7
              }}
              source={{
                uri: item.image
              }}
            />
            <Text style={{
              position: 'absolute',
              color: 'white',
              fontSize: 16,
              fontWeight: 500,
              left: 20,
              top: 20
              }}>
                {item.name}
            </Text>
            <MaterialCommunityIcons
              style={{
                position: 'absolute',
                color: 'white',
                bottom: 15,
                left: 20
              }}
              name='lightning-bolt'
              size={24}
              color='black'
            />
          </Pressable>
        ))
      }
    </View>
  )
}