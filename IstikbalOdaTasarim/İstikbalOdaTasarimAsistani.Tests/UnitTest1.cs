using IstikbalOdaTasarimAsistani.Controllers;
using IstikbalOdaTasarimAsistani.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace İstikbalOdaTasarimAsistani.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void DogruKullaniciGirisi_200OkVeTokenDonmeli()
        {
            // 1. ARRANGE

            var controller = new TasarimApiController(null!,null!,null!,null!);
            
            var loginModel = new LoginModel
            {
                KullaniciAdi = "admin",
                Sifre = "admin132"
            };

            // 2. ACT
            var result = controller.Login(loginModel) as OkObjectResult;

            // 3. ASSERT
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public void YanlisSifreGirisi_401UnauthorizedDonmeli()
        {
            // 1. ARRANGE
            var controller = new TasarimApiController(null!,null!,null!,null!);

            var loginRequest = new LoginModel
            {
                KullaniciAdi = "admin",
                Sifre = "yanlisSifre123"
            };

            // 2. ACT
            var result = controller.Login(loginRequest) as UnauthorizedObjectResult;

            // 3. ASSERT
            Assert.NotNull(result);
            Assert.Equal(401, result.StatusCode);
        }
    }
}