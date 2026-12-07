# Coin Door, version 2: Script Graph only

You build the whole game as one Script Graph on the Player, with no C#. The graph keeps its numbers in Variables on the Player: `coins`, `goal`, `label` and `door`.

How to read this guide: do one numbered step at a time.

- "Type:" in front of a code box means you type what is in the box, exactly (spaces and capitals matter).
- "Pick:" in front of a code box means you choose it from a list. You don't type it.
- Words in **bold** are buttons, fields and windows you look for on screen.
- A name marked "(check this name in Unity)" comes from Unity itself, not from a file this guide could read, so the words on your screen may differ a little.

Following this inside the Ogden_Unity_Scratch project? The finished scenes and graphs already exist under these names in `Assets/Scenes/Demos/CoinDoor/`. Save your scene and graph into a folder of your own (for example `Assets/Practice/`) wherever a step says where to save, so you don't overwrite them.

Graph tips: a node's arrow ports carry "do this next"; the round ports carry values. An arrow output connects to one input only. Search results with the same title can belong to different types, so pick the one named in the step.

## Make the scene

1. Open `CoinDoor0_Base`: in the **Project** window, go to `Assets/Scenes/Demos/CoinDoor` and double-click `CoinDoor0_Base`.
2. Choose **File > Save As**.
3. In the save window, Type: `CoinDoor2_ScriptGraph` as the file name, then click **Save**.

## Make the graph and its variables

4. In the **Project** window, go to `Assets/Scenes/Demos/CoinDoor/Graphs`.
5. Right-click inside it and choose **Create > Visual Scripting > Script Graph**.
6. Name it: Type: `CoinCollectorGraph`, then press Enter.
7. In the **Hierarchy**, click **Player**.
8. In the **Inspector**, click **Add Component > Visual Scripting > Script Machine**. Unity adds a **Variables** component with it.
9. In **Script Machine**, leave **Source** on Graph, and drag `CoinCollectorGraph` from the Project window into its **Graph** field.
10. In **Variables**, click the **(New Variable Name)** box and Type: `coins`.
11. Click the **+** button next to it.
12. Click the new variable's **Type** box. In its search, Type: `Integer`, then pick it.
13. Leave its **Value** at 0.
14. In **Variables**, click the **(New Variable Name)** box and Type: `goal`.
15. Click the **+** button next to it.
16. Click the new variable's **Type** box. In its search, Type: `Integer`, then pick it.
17. In its **Value** box, Type: `3`.
18. In **Variables**, click the **(New Variable Name)** box and Type: `label`.
19. Click the **+** button next to it.
20. Click the new variable's **Type** box. In its search, Type: `TMP_Text`, then pick it (check this name in Unity).
21. From the **Hierarchy**, drag **Canvas > Label** into its **Value** box.
22. In **Variables**, click the **(New Variable Name)** box and Type: `door`.
23. Click the **+** button next to it.
24. Click the new variable's **Type** box. In its search, Type: `Game Object`, then pick it.
25. From the **Hierarchy**, drag **Door** into its **Value** box.
26. Choose **File > Save**.
27. In **Script Machine**, click **Edit Graph**. The graph window opens.

## Pick up a coin

28. Right-click an empty spot in the graph. In the search box, Type: `On Trigger Enter 2D`, then press Enter. Put it on the far left.
29. Right-click an empty spot in the graph. In the search box, Type: `Compare Tag`, then pick **Component: Compare Tag (Tag)** (check this name in Unity).
30. In Compare Tag's **Tag** box, Type: `Coin`.
31. Drag from **On Trigger Enter 2D**'s Collider to **Compare Tag**'s first round input (the target).
32. Right-click an empty spot in the graph. In the search box, Type: `If`, then press Enter.
33. Drag from **On Trigger Enter 2D**'s arrow output to **If**'s arrow input.
34. Drag from **Compare Tag**'s round output to **If**'s round input (the condition).
35. Right-click an empty spot in the graph. In the search box, Type: `Get Game Object`, then pick **Component: Get Game Object** (check this name in Unity).
36. Drag from **On Trigger Enter 2D**'s Collider to **Get Game Object**'s first round input (the target).
37. Right-click an empty spot in the graph. In the search box, Type: `Destroy`, then pick **Object: Destroy (Obj)** (check this name in Unity).
38. Drag from **If**'s True to **Destroy**'s arrow input.
39. Drag from **Get Game Object**'s round output to **Destroy**'s Obj.

## Count it

40. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under Destroy.
41. In the new node's name box, Type: `coins`.
42. Right-click an empty spot in the graph. In the search box, Type: `Integer Literal`, then press Enter.
43. In the Integer Literal's box, Type: `1`.
44. Right-click an empty spot in the graph. In the search box, Type: `Add`, then pick **Math > Generic > Add** (check this name in Unity).
45. Drag from **Get Variable (coins)**'s round output to **Add**'s first round input.
46. Drag from **Integer Literal**'s round output to **Add**'s second round input.
47. Right-click an empty spot in the graph. In the search box, Type: `Set Object Variable`, then press Enter. Put it to the right of Destroy.
48. In the new node's name box, Type: `coins`.
49. Drag from **Destroy**'s arrow output to **Set Variable (coins)**'s arrow input.
50. Drag from **Add**'s round output to **Set Variable (coins)**'s round input.

## Show the count

51. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under Set Variable.
52. In the new node's name box, Type: `goal`.
53. Right-click an empty spot in the graph. In the search box, Type: `String Literal`, then press Enter.
54. In its box, Type: `Coins: ` (with a space after the colon).
55. Right-click an empty spot in the graph. In the search box, Type: `String Literal`, then press Enter.
56. In its box, Type: ` / ` (a space, a slash, a space).
57. Right-click an empty spot in the graph. In the search box, Type: `Add`, then pick **Math > Generic > Add** (check this name in Unity).
58. Click the new Add node. In its **Inputs** box at the top, Type: `4`.
59. Drag from **String Literal (Coins: )**'s round output to **Add (4 inputs)**'s first round input.
60. Drag from **Set Variable (coins)**'s round output (under the arrow) to **Add (4 inputs)**'s second round input.
61. Drag from **String Literal ( / )**'s round output to **Add (4 inputs)**'s third round input.
62. Drag from **Get Variable (goal)**'s round output to **Add (4 inputs)**'s fourth round input.
63. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under the 4-input Add.
64. In the new node's name box, Type: `label`.
65. Right-click an empty spot in the graph. In the search box, Type: `Set Text`, then pick **TMP_Text: Set Text** (check this name in Unity).
66. Drag from **Set Variable (coins)**'s arrow output to **Set Text**'s arrow input.
67. Drag from **Get Variable (label)**'s round output to **Set Text**'s first round input (the target).
68. Drag from **Add (4 inputs)**'s round output to **Set Text**'s second round input (the text).

## Open the door at 3

69. Right-click an empty spot in the graph. In the search box, Type: `Greater Or Equal`, then press Enter.
70. Drag from **Set Variable (coins)**'s round output (under the arrow) to **Greater Or Equal**'s A.
71. Drag from **Get Variable (goal)**'s round output to **Greater Or Equal**'s B.
72. Right-click an empty spot in the graph. In the search box, Type: `If`, then press Enter.
73. Drag from **Set Text**'s arrow output to **the new If**'s arrow input.
74. Drag from **Greater Or Equal**'s round output to **the new If**'s round input (the condition).
75. Right-click an empty spot in the graph. In the search box, Type: `Get Object Variable`, then press Enter. Put it under the new If.
76. In the new node's name box, Type: `door`.
77. Right-click an empty spot in the graph. In the search box, Type: `Set Active`, then pick **Game Object: Set Active (Value)** (check this name in Unity).
78. Leave Set Active's **Value** box unchecked, so it hides the door.
79. Drag from **the new If**'s True to **Set Active**'s arrow input.
80. Drag from **Get Variable (door)**'s round output to **Set Active**'s first round input (the target).

## Win at the flag

81. Right-click an empty spot in the graph. In the search box, Type: `Compare Tag`, then pick **Component: Compare Tag (Tag)** (check this name in Unity). Put it under the first Compare Tag.
82. In its **Tag** box, Type: `Exit`.
83. Drag from **On Trigger Enter 2D**'s Collider to **this Compare Tag**'s first round input (the target).
84. Right-click an empty spot in the graph. In the search box, Type: `If`, then press Enter.
85. Drag from **the first If**'s False to **this If**'s arrow input.
86. Drag from **this Compare Tag**'s round output to **this If**'s round input (the condition).
87. Right-click an empty spot in the graph. In the search box, Type: `Set Text`, then pick **TMP_Text: Set Text** (check this name in Unity).
88. In the box next to its second round input (the text), Type: `You win!`.
89. Drag from **this If**'s True to **this Set Text**'s arrow input.
90. Drag from **Get Variable (label)**'s round output to **this Set Text**'s first round input (the target).
91. Close the graph window. Unity saves the graph by itself.
92. Choose **File > Save**.

## Play it

93. Press **Play**. Walk onto each coin; the count goes up, and the third coin removes the door.
94. Walk onto the green flag. The top text says You win!

Your graph has 22 nodes and your scene now matches `CoinDoor2_ScriptGraph`. Open `Graphs/CoinCollectorGraph` to compare.
