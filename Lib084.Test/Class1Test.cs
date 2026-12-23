using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib084.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(84, Lib084.Class1.Value);
}
