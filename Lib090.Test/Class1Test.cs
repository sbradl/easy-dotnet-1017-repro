using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib090.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(90, Lib090.Class1.Value);
}
