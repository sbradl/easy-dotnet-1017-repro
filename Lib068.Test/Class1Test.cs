using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib068.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(68, Lib068.Class1.Value);
}
