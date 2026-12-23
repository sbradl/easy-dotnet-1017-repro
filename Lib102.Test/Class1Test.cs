using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib102.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(102, Lib102.Class1.Value);
}
