using System;
using Xunit;
using Zorgcentrum.domein;




namespace Zorgcentrum.Domein.Test
{
    public class VoedingsProductTest
    {
      
            // 
            [Fact]
            public void OngeldigRIZIV()
            {
                // Arrange


                Arts test = Arts.Create("12345678901", "Janssens", "Jan", "123456", "Cardioloog", new string[] { "Cardiologie" });

                // Assert
                Assert.True(test.IsOngeldigRIZIV());




        } }
}