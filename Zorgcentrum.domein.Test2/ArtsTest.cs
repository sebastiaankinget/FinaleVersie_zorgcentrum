using System;
using Xunit;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;


namespace Zorgcentrum.Domein.Test
{
    // ToDO: corrigeren naar ArtsTest
    public class ArtsTest

    {
      
            // 
            [Fact]
            public void OngeldigRIZIV()
            {
            
     
            // ToDo: ACT
            Result<Arts> resultaat = Arts.Create("54.12.10-395.38", "Janssens", "Jan", "1-39865-09", "Cardioloog", new string[] { "Cardiologie" });

            // Assert
            Assert.True(resultaat.IsFailure);
            //.IsOngeldigRIZIV());


            Assert.Contains(resultaat.Errors, error => error.Value == "RIZIV moet 11 nummers bevatten.");

        }

        [Fact]
        public void OngeldigRijksregisternummer()
        {


            // ToDo: ACT
            Result<Arts> resultaat = Arts.Create("54.12.10-395.38", "Janssens", "Jan", "1-39865-09-450", "Cardioloog", new string[] { "Cardiologie" });

            // Assert
            Assert.True(resultaat.IsFailure);
          


            Assert.Contains(resultaat.Errors, error => error.Value == "RIZIV moet 11 nummers bevatten.");

        }




    }
}