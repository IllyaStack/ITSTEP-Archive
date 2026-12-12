 #include <iostream>
 #include <cstdlib>
 #include <ctime>
 #include <string>

 using namespace std;

 string generatePassword() {
     string password;
     int passwordStrength;

     cout << "Виберіть рівень пароля (1 - пін-код, 2 - простий пароль, 3 - складний пароль): ";
     cin >> passwordStrength;

     if (passwordStrength == 1) {
         for (int i = 0; i < 4; ++i) {
             password += tostring(rand() % 10);
         }
     } else if (passwordStrength == 2) {
         int passwordLength = 6 + rand() % 3;
         string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

         for (int i = 0; i < passwordLength; ++i) {
             password += characters[rand() % characters.length()];
         }
     } else if (passwordStrength == 3) {
         int passwordLength = 8 + rand() % 5;
         string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()+-=";

         for (int i = 0; i < passwordLength; ++i) {
             password += characters[rand() % characters.length()];
         }
     }

     return password;
 }

 int main() {
     srand(time(0));
     string password = generatePassword();
     cout << "Згенерований пароль: " << password << endl;

     return 0;
 }