using NUnit.Framework;
using UnityEngine;
using TimeRewindGame.Core;
using TimeRewindGame.Player;

public class GameplayTests
{
    [Test]
    public void GameConfig_DefaultValues_AreConfigured()
    {
        var config = ScriptableObject.CreateInstance<GameConfig>();
        Assert.That(config.moveSpeed, Is.GreaterThan(0f));
        Assert.That(config.jumpForce, Is.GreaterThan(0f));
        Assert.That(config.maxHealth, Is.GreaterThan(0));
    }

    [Test]
    public void PlayerController_HealthStartsAtMax()
    {
        var obj = new GameObject("Player");
        var rb = obj.AddComponent<Rigidbody2D>();
        var box = obj.AddComponent<BoxCollider2D>();
        var sprite = obj.AddComponent<SpriteRenderer>();
        var player = obj.AddComponent<PlayerController2D>();

        Assert.That(player.MaxHealth, Is.GreaterThan(0));
        Assert.That(player.CurrentHealth, Is.EqualTo(player.MaxHealth));

        Object.DestroyImmediate(obj);
    }
}
