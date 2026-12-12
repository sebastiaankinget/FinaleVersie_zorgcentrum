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


                Arts test = Arts.Create("12345678901", "Janssens", "Jan", "1-39865-09-450", "Cardioloog", new string[] { "Cardiologie" });

      
            // Assert
            Assert.True(test.IsOngeldigRIZIV());




        } }
}