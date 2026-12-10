import 'react-native-get-random-values';
import 'react-native-url-polyfill/auto';
import Parse from 'parse/react-native.js';  
import AsyncStorage from '@react-native-async-storage/async-storage';

Parse.setAsyncStorage(AsyncStorage);
Parse.initialize(
    '5L2L5ZJvs8GJauzJorUN0oFzbSmHqF9MMyzMTt45', // APP_ID
    'hf5BqmBrvLvtXRjrltYpdlyLnr9unT8WJWpDbvkH'  // JS_Key
);
Parse.serverURL = 'https://parseapi.back4app.com/';


export default Parse;