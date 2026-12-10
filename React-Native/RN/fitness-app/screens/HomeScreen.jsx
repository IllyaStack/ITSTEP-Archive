import React, {useContext} from 'react'
import { StyleSheet, Text, View, Image, ScrollView } from 'react-native'
import { FitnessContext } from '../data-context/FitnessContext'
import Workouts from '../fragments/Workouts'

export default function HomeScreen() {
    // 1 - Data:
    const {workout, calories, minutes} = useContext(FitnessContext);

    // GUI:
    return (
      <ScrollView>
        <View style={styles.head}>
            {/** 1 */}
            <Text style={styles.caption}>
              HOME WORKOUTS
            </Text>
            {/** 2 */}
            <View style={styles.subHead}>
              <View>
                <Text style={styles.text1}>{workout}</Text>
                <Text style={styles.text2}>WORKOUTS</Text>
              </View>
              <View>
                <Text style={styles.text1}>{calories}</Text>
                <Text style={styles.text2}>CALORIES</Text>
              </View>
              <View>
                <Text style={styles.text1}>{minutes}</Text>
                <Text style={styles.text2}>MINUTES</Text>
              </View>
            </View>
            {/** 3 */}
            <View style={styles.imagePanel}>
              <Image style={styles.image} source={{
                uri: 'https://cdn-images.cure.fit/www-curefit-com/image/upload/c_fill,w_842,ar_1.2,q_auto:eco,dpr_2,f_auto,fl_progressive/image/test/sku-card-widget/gold2.png'
              }}/>
            </View>
            {/** 4 */}
            <Workouts />
        </View>
      </ScrollView>
    )
}

const styles = StyleSheet.create({
  head: {
      backgroundColor: '#cd853f',
      padding: 10,
      height: 200,
      width: '100%'
  },
  subHead: {
      flexDirection: 'row',
      alignItems: 'center',
      justifyContent: 'space-between',
      marginTop: 20
  },
  caption: {
      color: 'purple',
      fontWeight: 'bold',
      textAlign: 'center',
      marginTop: 20,
      fontSize: 19
  },
  text1:{
    textAlign: 'center',
    color: 'lightgreen',
    fontSize: 24
  },
  text2:{
    color: 'navy',
    fontSize: 17,
    marginTop: 6,
    fontWeight: 'bold'
  },
  imagePanel: {
    alignItems: 'center',
    justifyContent: 'center'
  },
  image: {
    width: '90%',
    height: 250,
    marginTop: 30,
    borderRadius: 7
  }
})