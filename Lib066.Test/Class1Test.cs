using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib066.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(66, Lib066.Class1.Value);
}
