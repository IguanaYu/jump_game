using NUnit.Framework;  // 测试框架
using UnityEngine;

public class NewTestScript
{
    [Test]
    public void SimpleAdditionTest()
    {
        int a = 1;
        int b = 2;
        int result = a + b;

        // 断言：期望 result 等于 3
        Assert.AreEqual(3, result);
    }
}
