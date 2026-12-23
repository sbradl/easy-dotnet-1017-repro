using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib014.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(14, Lib014.Class1.Value);
}
