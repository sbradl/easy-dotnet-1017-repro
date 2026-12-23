using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib044.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(44, Lib044.Class1.Value);
}
