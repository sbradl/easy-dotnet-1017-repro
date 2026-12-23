using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib092.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(92, Lib092.Class1.Value);
}
