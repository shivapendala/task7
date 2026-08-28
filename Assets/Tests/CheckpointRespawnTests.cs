using NUnit.Framework;
using UnityEngine;
using TimeRewindGame.Gameplay;

public class CheckpointRespawnTests
{
    [Test]
    public void CheckpointRespawnManager_StoresActiveCheckpointPosition()
    {
        var checkpoint = new GameObject("Checkpoint");
        checkpoint.transform.position = new Vector3(5f, 2f, 0f);

        var manager = checkpoint.AddComponent<CheckpointRespawnManager>();
        manager.SetCheckpoint(checkpoint.transform);

        Assert.That(manager.CurrentCheckpoint, Is.Not.Null);
        Assert.That(manager.GetRespawnPosition(), Is.EqualTo(new Vector3(5f, 2f, 0f)));

        Object.DestroyImmediate(checkpoint);
    }
}
