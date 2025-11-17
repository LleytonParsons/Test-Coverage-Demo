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

        var overBal = testAtm.withdraw(200);
        Assert.False(overBal);
        Assert.Equal(75, testAtm.getBalance());
    }

    [Fact]
    public void Test_Deposit_Success(){
        var result = testAtm.deposit(25);
        Assert.True(result);
        Assert.Equal(125, testAtm.getBalance());
    }

    [Fact]
    public void Test_Deposit_Failure(){
        var negBal = testAtm.deposit(-25);
        Assert.False(negBal);
        Assert.Equal(100, testAtm.getBalance());
    }
}