using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib078.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(78, Lib078.Class1.Value);
}
