using System;
using NUnit.Framework;
using BankAccountNS;

namespace BankTests
{
    [TestFixture]
    public class BankAccountTests
    {
        // Test 1: Debit hợp lệ
        [Test]
        public void Debit_WithValidAmount_UpdatesBalance()
        {
            // Arrange
            double beginningBalance = 11.99;
            double debitAmount = 4.55;
            double expected = 7.44;

            BankAccount account =
                new BankAccount("Mr. Bryan Walton", beginningBalance);

            // Act
            account.Debit(debitAmount);

            // Assert
            Assert.That(account.Balance,
                Is.EqualTo(expected).Within(0.001));
        }

        // Test 2: Debit số âm
        [Test]
        public void Debit_WhenAmountIsLessThanZero_ShouldThrowArgumentOutOfRange()
        {
            // Arrange
            double beginningBalance = 11.99;
            double debitAmount = -100.00;

            BankAccount account =
                new BankAccount("Mr. Bryan Walton", beginningBalance);

            // Act + Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => account.Debit(debitAmount));
        }

        // Test 3: Debit lớn hơn balance
        [Test]
        public void Debit_WhenAmountIsMoreThanBalance_ShouldThrowArgumentOutOfRange()
        {
            // Arrange
            double beginningBalance = 11.99;
            double debitAmount = 20.0;

            BankAccount account =
                new BankAccount("Mr. Bryan Walton", beginningBalance);

            // Act + Assert
            Assert.Throws<ArgumentOutOfRangeException>(
                () => account.Debit(debitAmount));
        }
    }
}