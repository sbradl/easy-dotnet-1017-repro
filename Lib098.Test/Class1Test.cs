using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib098.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(98, Lib098.Class1.Value);
}
