import React from 'react'
import { 
    StyleSheet, Text, View, TouchableOpacity
} from 'react-native'


export default function NewsCard({article, onPress}) {

    // 1
    const imageUrl = article.urlToImage || 'https'


    // GUI:
    return (
        <TouchableOpacity
            style={styles.card}
            onPress={onPress}
        >
        <Image
            source={{ uri: imageUrl}}
            style={styles.image}
        />
        <View style={styles.textContainer}>
            <Text style={styles.title} numberOfLines={2}>
                {article.title}
            </Text>
            <Text>
                Джерело: {article.source.name || 'Невідомо'}
            </Text>
        </View>
        </TouchableOpacity>
    )
}

const styles = StyleSheet.create({
    card: {
        backgroundColor: '#fff',
        borderRadius:8,
        marginHorizontal: 16,
        marginVertical: 8,
        overflow: 'hidden',
        elevation: 3,
        shadowColor: '#000',
        shadowOffset: {width: 0, height: 2},
        shadowOpacity: 0.1,
        shadowRadius: 4,
        flexDirection: 'row'
    },
    image: {
        width: 100,
        height: 100,
        resizeMode: 'cover'
    },
    textContainer:{
        padding: 10,
        flex: 1
    },
    title: {
        fontSize: 16,
        fontWeight: 'bold',
        marginBottom: 4,        
    },
    source:{
        fontSize: 12,
        color:'gray'
    }

})