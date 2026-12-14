# Coin Door, version 3: Hybrid (C# blocks plus one small graph)

Your teacher gives you three small C# blocks that do the work: **Counter** counts and shows the count, **Door** opens, **Message** shows words. You build the rules in one small Script Graph on the Player, including the "3 coins yet?" check. You type no C#.

How to read this guide: do one numbered step at a time.

- "Type:" in front of a code box means you type what is in the box, exactly (spaces and capitals matter).
- "Pick:" in front of a code box means you choose it from a list. You don't type it.
- Words in **bold** are buttons, fields and windows you look for on screen.
- A name marked "(check this name in Unity)" comes from Unity itself, not from a file this guide could read, so the words on your screen may differ a little.

Following this inside the Ogden_Unity_Scratch project? The finished scenes and graphs already exist under these names in `Assets/Scenes/Demos/CoinDoor/`. Save your scene and graph into a folder of your own (for example `Assets/Practice/`) wherever a step says where to save, so you don't overwrite them.

## Make the scene

1. Open `CoinDoor0_Base`: in the **Project** window, go to `Assets/Scenes/Demos/CoinDoor` and double-click `CoinDoor0_Base`.
2. Choose **File > Save As**.
3. In the save window, Type: `CoinDoor3_Hybrid` as the file name, then click **Save**.

## Get the blocks

4. Download `Counter.cs`, `Door.cs` and `Message.cs` from your teacher and drop them into `Assets/Scripts/`. (In this project they're already in `Assets/Scripts/CoinDoor/`, so skip this step here.)
5. Choose **Edit > Project Settings**.
6. In the list on the left, click **Visual Scripting**.
7. Open **Node Library** and click **Regenerate Nodes**. Wait for the "Regenerate Nodes completed" box and click **OK**. Now Counter, Door and Message show up in the graph search.
8. Close the Project Settings window.

## Put the blocks in the scene

9. Choose **GameObject > Create Empty**.
10. Rename it: in the **Inspector**'s name box, Type: `CoinCounter`, then press Enter.
11. Click **Add Component > Scripts > Counter** (check this name in Unity).
12. From the **Hierarchy**, drag **Canvas > Label** into Counter's **Label** field. Leave **Goal** at 3 and **Prefix** as it is.
13. In the **Hierarchy**, click **Door**.
14. Click **Add Component > Scripts > Door** (check this name in Unity).
15. In the **Project** window, find `Assets/Assets2D/Kenney - New Platformer Pack v1.1/Sprites/Tiles/Default/door_open.png` and drag it into Door's **Open Sprite** field.
16. In the **Hierarchy**, click **Canvas > Label**.
17. Click **Add Component > Scripts > Message** (check this name in Unity).

## Make the graph and its variables

18. In the **Project** window, go to `Assets/Scenes/Demos/CoinDoor/Graphs`.
19. Right-click inside it and choose **Create > Visual Scripting > Script Graph**.
20. Name it: Type: `CoinRules`, then press Enter.
21. In the **Hierarchy**, click **Player**.
22. Click **Add Component > Visual Scripting > Script Machine**. Unity adds a **Variables** component with it.
23. In **Script Machine**, leave **Source** on Graph, and drag `CoinRules` into its **Graph** field.
24. In **Variables**, click the **(New Variable Name)** box and Type: `counter`.
25. Click the **+** button next to it.
26. Click the new variable's **Type** box. In its search, Type: `Counter`, then pick it.
27. From the **Hierarchy**, drag **CoinCounter** into its **Value** box.
28. In **Variables**, click the **(New Variable Name)** box and Type: `door`.
29. Click the **+** button next to it.
30. Click the new variable's **Type** box. In its search, Type: `Door`, then pick it.
31. From the **Hierarchy**, drag **Door** into its **Value** box.
32. In **Variables**, click the **(New Variable Name)** box and Type: `message`.
33. Click the **+** button next to it.
34. Click the new variable's **Type** box. In its search, Type: `Message`, then pick it.
35. From the **Hierarchy**, drag **Canvas > Label** into its **Value** box.
36. Choose **File > Save**.
37. In **Script Machine**, click **Edit Graph**.

## Pick up a coin

38. Right-click an empty spot in the graph. In the search box, Type: `On Trigger Enter 2D`, then press Enter. Put it on the far left.
39. Right-click an empty spot in the graph. In the search box, Type: `Compare Tag`, then pick **Component: Compare Tag (Tag)** (check this name in Unity).
40. In Compare Tag's **Tag** box, Type: `Coin`.
41. Drag from **On Trigger Enter 2D**'s Collider to **Compare Tag**'s first round input (the target).
42. Right-click an empty spot in the graph. In the search box, Type: `If`, then press Enter.
43. Drag from **On Trigger Enter 2D**'s arrow output to **If**'s arrow input.
44. Drag from **Compare Tag**'s round output to **If**'s round input (the condition).
45. Right-click an empty spot in the graph. In the search box, Type: `Get Game Object`, then pick **Component: Get Game Object** (check this name in Unity).
46. Drag from **On Trigger Enter 2D**'s Collider to **Get Game Object**'s first round input (the target).
47. Right-click an empty spot in the graph. In the search box, Type: `Destroy`, then pick **Object: Destroy (Obj)** (check this name in Unity).
48. Drag from **If**'s True to **Destroy**'s arrow input.
49. Drag from **Get Game Object**'s round output to **Destroy**'s Obj.

## Count it with the Counter block

50. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under Destroy.
51. In the new node's name box, Type: `counter`.
52. Right-click an empty spot in the graph. In the search box, Type: `Add One`, then pick **Counter: Add One** (check this name in Unity).
53. Drag from **Destroy**'s arrow output to **Add One**'s arrow input.
54. Drag from **Get Variable (counter)**'s round output to **Add One**'s first round input (the target).

## Decide: 3 coins yet?

55. Right-click an empty spot in the graph. In the search box, Type: `Get Count`, then pick **Counter: Get Count** (check this name in Unity).
56. Drag from **Get Variable (counter)**'s round output to **Get Count**'s first round input (the target).
57. Right-click an empty spot in the graph. In the search box, Type: `Get Goal`, then pick **Counter: Get Goal** (check this name in Unity).
58. Drag from **Get Variable (counter)**'s round output to **Get Goal**'s first round input (the target).
59. Right-click an empty spot in the graph. In the search box, Type: `Greater Or Equal`, then press Enter.
60. Drag from **Get Count**'s round output to **Greater Or Equal**'s A.
61. Drag from **Get Goal**'s round output to **Greater Or Equal**'s B.
62. Right-click an empty spot in the graph. In the search box, Type: `If`, then press Enter.
63. Drag from **Add One**'s arrow output to **the new If**'s arrow input.
64. Drag from **Greater Or Equal**'s round output to **the new If**'s round input (the condition).
65. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under the new If.
66. In the new node's name box, Type: `door`.
67. Right-click an empty spot in the graph. In the search box, Type: `Open`, then pick **Door: Open** (check this name in Unity).
68. Drag from **the new If**'s True to **Open**'s arrow input.
69. Drag from **Get Variable (door)**'s round output to **Open**'s first round input (the target).

## Win at the flag

70. Right-click an empty spot in the graph. In the search box, Type: `Compare Tag`, then pick **Component: Compare Tag (Tag)** (check this name in Unity). Put it under the first Compare Tag.
71. In its **Tag** box, Type: `Exit`.
72. Drag from **On Trigger Enter 2D**'s Collider to **this Compare Tag**'s first round input (the target).
73. Right-click an empty spot in the graph. In the search box, Type: `If`, then press Enter.
74. Drag from **the first If**'s False to **this If**'s arrow input.
75. Drag from **this Compare Tag**'s round output to **this If**'s round input (the condition).
76. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under this If.
77. In the new node's name box, Type: `message`.
78. Right-click an empty spot in the graph. In the search box, Type: `Show`, then pick **Message: Show (Text)** (check this name in Unity).
79. In Show's **Text** box, Type: `You win!`.
80. Drag from **this If**'s True to **Show**'s arrow input.
81. Drag from **Get Variable (message)**'s round output to **Show**'s first round input (the target).
82. Close the graph window.
83. Choose **File > Save**.

## Play it

84. Press **Play**. Walk onto each coin; the count goes up, and the third coin opens the door (it shows the open door and lets you through).
85. Walk onto the green flag. The top text says You win!

Your graph has 17 nodes and your scene now matches `CoinDoor3_Hybrid`. Open `Graphs/CoinRules` to compare.
