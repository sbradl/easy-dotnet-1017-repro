using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Lib046.Test;

[TestClass]
public class Class1Test
{
    [TestMethod]
    public void Value_IsSet() => Assert.AreEqual(46, Lib046.Class1.Value);
}
