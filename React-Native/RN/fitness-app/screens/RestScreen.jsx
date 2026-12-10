import React, { useEffect, useState } from 'react'
import { useNavigation } from '@react-navigation/native'

import { 
  StyleSheet, Text, View, Image,
} from 'react-native'


export default function RestScreen() {

  // Nav:
  const navigation = useNavigation()

    // Vars:
    const backTimerId = 1

  // Hooks:
  const [timeLeft, setTimeLeft] = useState(10)

  // Start Timer function:
  function startTimer() {
    setTimeout(() => {
        if(timeLeft <= 0){
            clearTimeout(backTimerId)
            navigation.goBack()
        }else{
            setTimeLeft(timeLeft - 1)
        }
    }, 1000);
  }

  // On Start Screen:
  useEffect(()=>{
    startTimer()
    return () => {
        clearTimeout(backTimerId)
    }
  })

  // Data:
  const exercises = route.params.exercises
  const currentExercise = exercises[index];

  return (
    <View>
      <Image
        source={{uri: 'https://cdn-images.cure.fit/www-curefit-com/image/upload/fl_progressive,f_auto,q_auto:eco,w_500,ar_500:300,c_fit/dpr_2/image/carefit/bundle/CF01032_magazine_2.png%27'}}
        style={{width:'100', height:420}}
      />
      <Text style={{ fontSize:30,fontWeight: 'bold', marginTop:50,
        textAlign:'center', color:'purple'
       }}>
            TALE A BREAK!
      </Text>
      <Text style={{ fontSize:50,fontWeight: 'bold', marginTop:50,
        textAlign:'center', color:'red'
       }}>
            {timeLeft}
      </Text>
    </View>
  )
}

const styles = StyleSheet.create({})