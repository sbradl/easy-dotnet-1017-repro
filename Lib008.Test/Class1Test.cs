using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib008.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(8, Lib008.Class1.Value);
}
