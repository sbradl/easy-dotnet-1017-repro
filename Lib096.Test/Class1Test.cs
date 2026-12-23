using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib096.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(96, Lib096.Class1.Value);
}
