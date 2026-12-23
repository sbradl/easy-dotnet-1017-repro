using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib028.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(28, Lib028.Class1.Value);
}
