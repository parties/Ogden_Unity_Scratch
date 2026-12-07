// CoinDoorTests.cs
//
// EditMode tests for the Coin Door demo (plan 2026-12-06_coin-door-scripting-styles).
// They reach the game only through Unity types and object names, because a
// test assembly cannot reference Assembly-CSharp. Build the scenes first with
// Coin Door > Build Demo.

using System.Collections;
using System.Linq;
using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public class CoinDoorTests
{
    const string Folder = "Assets/Scenes/Demos/CoinDoor/";

    static readonly string[] VersionScenes =
    {
        Folder + "CoinDoor1_CSharp.unity",
        Folder + "CoinDoor2_ScriptGraph.unity",
        Folder + "CoinDoor3_Hybrid.unity",
        Folder + "CoinDoor4_UnityEvents.unity",
    };

    [UnityTest]
    public IEnumerator Playthrough([ValueSource(nameof(VersionScenes))] string scene)
    {
        EditorSceneManager.OpenScene(scene, OpenSceneMode.Single);
        yield return new EnterPlayMode();

        var body = Find("Player").GetComponent<Rigidbody2D>();
        var door = Find("Door");
        var label = Find("Label").GetComponent<TMP_Text>();
        Assert.IsNotNull(body, "Player has no Rigidbody2D");
        Assert.IsNotNull(label, "Label has no TMP_Text");

        Assert.AreEqual("Coins: 0 / 3", label.text, "starting label");
        Assert.IsTrue(Blocks(door), "door blocks at the start");

        for (int i = 1; i <= 3; i++)
        {
            var coin = Find("Coin" + i);
            body.position = coin.transform.position;
            yield return WaitForPhysics();

            Assert.IsTrue(GameObject.Find("Coin" + i) == null, "Coin" + i + " still there after the touch");
            Assert.AreEqual("Coins: " + i + " / 3", label.text, "label after coin " + i);
            Assert.AreEqual(i < 3, Blocks(door), "door blocking after coin " + i);
        }

        body.position = Find("Exit").transform.position;
        yield return WaitForPhysics();
        Assert.AreEqual("You win!", label.text, "label after touching Exit");

        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator BaseSceneHasNoRules()
    {
        EditorSceneManager.OpenScene(Folder + "CoinDoor0_Base.unity", OpenSceneMode.Single);
        yield return new EnterPlayMode();

        var body = Find("Player").GetComponent<Rigidbody2D>();
        var door = Find("Door");
        var label = Find("Label").GetComponent<TMP_Text>();
        var coins = new GameObject[3];
        for (int i = 1; i <= 3; i++) coins[i - 1] = Find("Coin" + i);

        foreach (var coin in coins)
        {
            body.position = coin.transform.position;
            yield return WaitForPhysics();
        }
        body.position = Find("Exit").transform.position;
        yield return WaitForPhysics();

        for (int i = 1; i <= 3; i++)
            Assert.IsTrue(GameObject.Find("Coin" + i) != null, "Coin" + i + " was picked up in the base scene");
        Assert.AreEqual("Coins: 0 / 3", label.text, "base label changed");
        Assert.IsTrue(Blocks(door), "base door stopped blocking");

        yield return new ExitPlayMode();
    }

    [Test]
    [TestCase(Folder + "Graphs/CoinCollectorGraph.asset", 22)]
    [TestCase(Folder + "Graphs/CoinRules.asset", 17)]
    public void GraphShape(string path, int units)
    {
        var asset = AssetDatabase.LoadAssetAtPath<ScriptGraphAsset>(path);
        Assert.IsNotNull(asset, "no Script Graph at " + path);

        var list = asset.graph.units.ToList();
        Assert.AreEqual(units, list.Count, "unit count in " + path);

        for (int i = 0; i < list.Count; i++)
        {
            for (int j = i + 1; j < list.Count; j++)
            {
                var a = list[i].position;
                var b = list[j].position;
                bool overlap = Mathf.Abs(a.x - b.x) < 240f && Mathf.Abs(a.y - b.y) < 120f;
                Assert.IsFalse(overlap, list[i].GetType().Name + " at " + a + " sits on " + list[j].GetType().Name + " at " + b);
            }
        }
    }

    static GameObject Find(string name)
    {
        var found = GameObject.Find(name);
        Assert.IsNotNull(found, "no active object named " + name);
        return found;
    }

    static bool Blocks(GameObject door)
    {
        return door.activeInHierarchy && door.GetComponent<Collider2D>().enabled;
    }

    // In an EditMode [UnityTest], yielding WaitForFixedUpdate is one editor
    // tick, not a physics step, so poll the fixed clock instead.
    static IEnumerator WaitForPhysics()
    {
        float start = Time.fixedTime;
        double giveUp = Time.realtimeSinceStartupAsDouble + 5.0;
        while (Time.fixedTime - start < 2f * Time.fixedDeltaTime - 0.0001f)
        {
            if (Time.realtimeSinceStartupAsDouble > giveUp) Assert.Fail("physics did not step");
            yield return null;
        }
        yield return null;
    }
}
