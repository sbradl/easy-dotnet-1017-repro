using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib010.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(10, Lib010.Class1.Value);
}
