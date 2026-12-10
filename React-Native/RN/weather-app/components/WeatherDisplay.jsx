import { StyleSheet, Text, View, ScrollView, Image } from 'react-native'
import React from 'react'

const FORECAST_DAYS = 3;

export default function WeatherDisplay({weatherData}) {
    // 1
    if (!weatherData) {
        return null;
    }

    // 2
    const {location, current, forecast} = weatherData;

    // 3
    const ForecastItem = ({dayData}) => {
        const {date, day} = dayData;
        const dateObject = new Date(date);
        const dayName = dateObject.toLocaleDateString('uk-UA', {
            weekday: 'short'
        });

        const formattetdDate = dateObject.toLocaleDateString('uk-UA',{
            day:'numeric',
            month: 'short'
        })

        const today = new Date().toLocaleString('uk-UA', {
           weekday:'short' 
        });

        const displayDay = dayName === today ? 'Сьогодні' : dayName;
    };

    // 4
    const forecastList = () => {
        // 1
        if(!forecast || !forecast.forecastday){
            return null;
        }

        // 2
        const forecastDays = forecast.forecastday;
        const futureForecast = forecastDays.slice(1);

        // 3
        return (
            <View style={styles.forecastListContainer}>
                <Text style={styles.forecastHeader}>
                    Прогноз на {FORECAST_DAYS - 1} дні:
                </Text>
                <ScrollView
                    horizontal={true}
                    showsHorizontalScrollIndicator={false}
                    style={styles.horizontalScroll}
                >
                    {futureForecast.map((dayData, index) => (
                        <ForecastItem key={index} dayData={dayData}/>
                    ))}
                </ScrollView>
            </View> 
        );
    }

    // GUI:
    return (
        <View style={forecastStyles.itemContainer}>
            <Text style={forecastStyles.dateText}>
                {displayDay}, {formattedDate}
            </Text>

            {day.condition.icon && (
                <Image
                    source={{ uri: `http:${day.condition.icon}`}}
                    style={forecastStyles.icon}
                />
            )}
            <View style={forecastStyles.tempContainer}>
                <Text style={forecastStyles.maxTemp}>
                    {Math.round(day.maxTemp_c)} C
                </Text>
                <Text style={forecastStyles.minTemp}>
                    {Math.round(day.minTemp_c)} C
                </Text>
            </View>

            <Text style={forecastStyles.conditionText} numberOfLines={1}>
                {day.conditionText}
            </Text>
        </View>
    )

    // 5
    return (
        <>

        </>
    )
}

const styles = StyleSheet.create({})