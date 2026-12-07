# Coin Door, version 4: UnityEvents only

Your teacher gives you four small C# blocks. You connect them in the Inspector with UnityEvents: each coin's **TouchEvent** tells the **Counter** to add one and hides the coin, the Counter opens the **Door** when it reaches its goal, and the flag's TouchEvent shows You win! with **Message**. No code and no graph.

How to read this guide: do one numbered step at a time.

- "Type:" in front of a code box means you type what is in the box, exactly (spaces and capitals matter).
- "Pick:" in front of a code box means you choose it from a list. You don't type it.
- Words in **bold** are buttons, fields and windows you look for on screen.
- A name marked "(check this name in Unity)" comes from Unity itself, not from a file this guide could read, so the words on your screen may differ a little.

Following this inside the Ogden_Unity_Scratch project? The finished scenes and graphs already exist under these names in `Assets/Scenes/Demos/CoinDoor/`. Save your scene and graph into a folder of your own (for example `Assets/Practice/`) wherever a step says where to save, so you don't overwrite them.

## Make the scene

1. Open `CoinDoor0_Base`: in the **Project** window, go to `Assets/Scenes/Demos/CoinDoor` and double-click `CoinDoor0_Base`.
2. Choose **File > Save As**.
3. In the save window, Type: `CoinDoor4_UnityEvents` as the file name, then click **Save**.

## Get the blocks

4. Download `TouchEvent.cs`, `Counter.cs`, `Door.cs` and `Message.cs` from your teacher and drop them into `Assets/Scripts/`. (In this project they're already in `Assets/Scripts/CoinDoor/`, so skip this step here.)

## Put the blocks in the scene

5. Choose **GameObject > Create Empty**.
6. Rename it: in the **Inspector**'s name box, Type: `CoinCounter`, then press Enter.
7. Click **Add Component > Scripts > Counter** (check this name in Unity).
8. From the **Hierarchy**, drag **Canvas > Label** into Counter's **Label** field. Leave **Goal** at 3 and **Prefix** as it is.
9. In the **Hierarchy**, click **Door**.
10. Click **Add Component > Scripts > Door** (check this name in Unity).
11. In the **Project** window, find `Assets/Assets2D/Kenney - New Platformer Pack v1.1/Sprites/Tiles/Default/door_open.png` and drag it into Door's **Open Sprite** field.
12. In the **Hierarchy**, click **Canvas > Label**.
13. Click **Add Component > Scripts > Message** (check this name in Unity).

## 3 coins open the door

14. In the **Hierarchy**, click **CoinCounter**.
15. Under Counter's **On Goal Reached**, click **+**.
16. From the **Hierarchy**, drag **Door** into the new row's object box.
17. In the row's function list, Pick: `Door > Open ()`.

## Each coin counts and hides

18. In the **Hierarchy**, click **Coin1**.
19. Click **Add Component > Scripts > Touch Event** (check this name in Unity). Leave **Target Tag** on Player.
20. Under **On Touched**, click **+**.
21. From the **Hierarchy**, drag **CoinCounter** into the new row's object box.
22. In the row's function list, Pick: `Counter > AddOne ()`.
23. Under **On Touched**, click **+** again.
24. From the **Hierarchy**, drag **Coin1** itself into the second row's object box.
25. In that row's function list, Pick: `GameObject > SetActive (bool)`. Leave its box unchecked, so the coin hides.
26. In the **Hierarchy**, click **Coin2**.
27. Click **Add Component > Scripts > Touch Event** (check this name in Unity). Leave **Target Tag** on Player.
28. Under **On Touched**, click **+**.
29. From the **Hierarchy**, drag **CoinCounter** into the new row's object box.
30. In the row's function list, Pick: `Counter > AddOne ()`.
31. Under **On Touched**, click **+** again.
32. From the **Hierarchy**, drag **Coin2** itself into the second row's object box.
33. In that row's function list, Pick: `GameObject > SetActive (bool)`. Leave its box unchecked, so the coin hides.
34. In the **Hierarchy**, click **Coin3**.
35. Click **Add Component > Scripts > Touch Event** (check this name in Unity). Leave **Target Tag** on Player.
36. Under **On Touched**, click **+**.
37. From the **Hierarchy**, drag **CoinCounter** into the new row's object box.
38. In the row's function list, Pick: `Counter > AddOne ()`.
39. Under **On Touched**, click **+** again.
40. From the **Hierarchy**, drag **Coin3** itself into the second row's object box.
41. In that row's function list, Pick: `GameObject > SetActive (bool)`. Leave its box unchecked, so the coin hides.

## Win at the flag

42. In the **Hierarchy**, click **Exit**.
43. Click **Add Component > Scripts > Touch Event** (check this name in Unity). Leave **Target Tag** on Player.
44. Under **On Touched**, click **+**.
45. From the **Hierarchy**, drag **Canvas > Label** into the new row's object box.
46. In the row's function list, Pick: `Message > Show (string)`.
47. In the text box that appears under it, Type: `You win!`.
48. Choose **File > Save**.

## Play it

49. Press **Play**. Walk onto each coin; the count goes up, and the third coin opens the door.
50. Walk onto the green flag. The top text says You win!

Your scene now matches `CoinDoor4_UnityEvents`. The "3 coins yet?" check is inside the Counter block: it runs **On Goal Reached** when its count equals **Goal**.
