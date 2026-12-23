using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib076.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(76, Lib076.Class1.Value);
}
