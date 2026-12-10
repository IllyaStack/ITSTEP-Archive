import React from 'react'
import { 
  StyleSheet, Text, View, Image, ScrollView, Linking, Button
} from 'react-native'

export default function ArticleScreen({route}) {
    // 1
    const defaultImg = 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTdiCq35EUQZMNgUOVJkxHIBPAua7Xzdx2w9Q&s';
    const { article } = route.params;
    const imageUrl = article.urlToImage || defaultImg;

    // 2
    const openLink = ()=>{
        Linking.openURL(article.url);
    };

    // GUI:
    return (
        <ScrollView>
            <Text style={styles.title}>
                {article.title}
            </Text>
            <Image
                source={{
                    uri: imageUrl
                }}
                style={
                    styles.image
                }
            />
            <View style={styles.metaContainer}>
                <Text style={styles.source}>

                </Text>
                {
                    article.autor
                }
            </View>
        </ScrollView>
    )
}

const styles = StyleSheet.create({})