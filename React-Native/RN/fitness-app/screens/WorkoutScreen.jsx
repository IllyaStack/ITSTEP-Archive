import React, {useContext} from 'react'
import { useNavigation, useRoute } from '@react-navigation/native'

import { 
  StyleSheet, Text, View, Image, Pressable, ScrollView
} from 'react-native'

import { FitnessContext } from '../data-context/FitnessContext'
import { Ionicons, AntDesign } from '@expo/vector-icons'

export default function WorkoutScreen() {
  // Nav:
  const route = useRoute();
  const navigation = useNavigation();

  // Context:
  const { completed, setCompleted } = useContext(FitnessContext);

  // Data:
  const workoutId = route.params.id;

  // GUI:
  return (
    <React.Fragment>
      <ScrollView style={{
        backgroundColor: 'whitesmoke'
      }} showsVerticalScrollIndicator={true}>
        <Image
          style={{
            width: '100%',
            height: 250
          }}
          source={{
            uri: route.params.image
          }}
        />
        <Ionicons
          onPress={() => navigation.goBack()}
          name='arrow-back-outline'
          style={{
            position: 'absolute',
            left: 20,
            top: 20,
          }}
          color='white'
          size={28}
        />
        {route.params.exercises.map((item, index) => (
            <Pressable
              key={index}
              style={{
                margin: 10,
                flexDirection: 'row',

              }}>
                <Image
                  source={{
                    uri: item.image
                  }}
                  style={{
                    width:150,
                    height:100
                  }}
                />
                <View style={{ marginLeft: 10 }}>
                  <Text style={{
                    fontSize: 18,
                    fontWeight: 600,
                    width: 170,
                    color: 'teal'
                  }}>
                    {item.name}
                  </Text>
                  <Text style={{
                    fontSize: 21,
                    fontWeight: 600,
                    marginTop: 4,
                    color: 'red'
                  }}>
                    {item.sets}
                  </Text>
                </View>
                {completed.includes(item.name) ? (
                    <AntDesign
                      name='checkcircle'
                      color='green'
                      size={24} 
                      style={{
                        marginLeft: 40
                      }}
                    />
                ) : (
                    null
                )}
            </Pressable>
        ))}
        <Pressable
          onPress={() => {
            navigation.navigate('Fit', {
              exercises: route.params.exercises
            })
            setCompleted([])
          }}
          style={{
            backgroundColor: 'navy',
            padding: 10,
            margin: 'auto',
            marginVertical: 20,
            borderRadius: 6,
            width: 120
          }}
        >
          <Text style={{
            textAlign: 'center',
            color: 'white',
            fontSize: 15,
            fontWeight: 600
          }}>
            START
          </Text>
        </Pressable>
      </ScrollView>
    </React.Fragment>
  )
}

const styles = StyleSheet.create({})