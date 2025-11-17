namespace AtmServices.Test;
using AtmServices;
public class AtmTests
{
    ATM testAtm;
    int initialBalance = 100;
    public AtmTests(){
        testAtm = new ATM(initialBalance);
    }

    [Fact]
    public void Test_Withdraw(){
        var result = testAtm.withdraw(25);
        Assert.True(result);
        Assert.Equal(75, testAtm.getBalance());

    }
}