using NUnit.Framework;
using TimeRewindGame.Time;
using UnityEngine;

public class TimeRewindTests
{
    [Test]
    public void TimeRecordFrameStoresPositionAndVelocity()
    {
        var frame = new TimeRecordFrame
        {
            position = new Vector3(1f, 2f, 3f),
            velocity = new Vector3(4f, 5f, 6f),
            rotation = 90f,
            health = 3,
            active = true
        };

        Assert.That(frame.position.x, Is.EqualTo(1f));
        Assert.That(frame.velocity.y, Is.EqualTo(5f));
        Assert.That(frame.active, Is.True);
    }
}
