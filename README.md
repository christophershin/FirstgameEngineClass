##GameEngineExam

#Singleton and Factory


For singletons, I implemented them for the wave manager and the Game HUD since I would need them to be globally accessible, particularly the Game HUD. The reason why is because I didn't have a clean way to add subjects and so notify the observer which I would cover in the next section. The wave manager essentially spawns enemies and forms them in rows and columns like in the game. I also wanted the wave manager to update the speed of the enemies the more enemies the player destroys. 


For factories, I used them for the enemies. I made two, which are basic and shooter aliens. Due to time constraints, I couldn't make the enemies attack however, I made an interface for enemySpawners as the spawn logic isn't going to change per enemy. I also made an abstract base enemy that the aliens would inherit. This base Enemy holds many functions like deactivating and activating, as well as taking damage and collision. This is so I didn't have to rewrite code for other enemies. 




#Observer & State

For Observers, I made it so that the enemies would notify the Game HUD that they are destroyed and update the score. This is done in the GameHUD and would update the score and other stats, though unfortunately I couldn't make the score work in time. The 




#Dirty Flag & Object Pooling


For Dirty Flag, I basically used Unity's isactive boolean as the dirty flag. Setting it when used and deactivating it when destroyed. For Object pooling, I wanted to use it for enemies and projectiles, though I only had time for enemies. For enemies, it's to reduce garbage collection by not using the Destroy function as much.





#Plugin / DLL:
 For plugins, I added FMOD to the game as I thought it would add cool sounds and dynamic music to the game. Though with development time I wanted to do other implementations first and so the plugin doesn't add much to the project. 



Sources:

- For the player movement, I used a script from the last practical redo where we did snake.
- Fmod Plugin: https://www.youtube.com/watch?v=9ehp1aqtDuI

Many of the scripts I used were from my final course project, though here are some of the sources I used for some implementations. 
https://www.youtube.com/watch?v=NY_fzd8g5MU
https://www.youtube.com/watch?v=vX8ewYpbIGk
https://www.geeksforgeeks.org/c-sharp/object-pooling-in-unity/

Course slides:
https://learn.ontariotechu.ca/courses/40729/files/6485310?module_item_id=923232
https://learn.ontariotechu.ca/courses/40729/files/6605717?module_item_id=931566
