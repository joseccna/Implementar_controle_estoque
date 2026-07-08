using ControleEstoque.API.Controllers;
using ControleEstoque.API.DTOs;
using ControleEstoque.API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleEstoque.API.Tests.Controllers
{
    public class UsuariosControllerTests
    {

        [Fact]
        public async Task Autenticar_QuandoCredencialInvalida_RetornaUnauthorized()
        {
            //UsuariosController.Autenticar(LoginDto)
            //UsuarioService.Autenticar(LoginDto) -> MOCK (fazser um fake do retorno do login)
            //Assert (se retornou um Unautrhorized)

            // Arrange
            var login = new LoginDto { Email = "teste@mail.com", Senha = "senha" };
            var loginIncorreto = new LoginDto { Email = "teste@mail.com", Senha = "senha123" };
            var service = new Mock<IUsuarioService>();
            service.Setup(s => s.AutenticarAsync(loginIncorreto)).ReturnsAsync((TokenDto?)null); // Simula retorno nulo para credenciais inválidas
            var controller = new UsuariosController(service.Object);

            //Action
            var result = await controller.Autenticar(login);


            //Assert
            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Contains("Login ou Senha Incorretos!", unauthorized.Value?.ToString());
        }


        [Fact]
        public async Task RegistraCliente_QuandoSucess_DeveRetornarCreatedAtAction() 
        {

            // Arrage
            var usuario = new CriarClienteDto
            {
                Nome = "Teste",
                Email = "teste@mail.com",
                Senha = "senha",
                CPF = "12345678900"
            };
            var usuarioServiceMock = new Mock<IUsuarioService>();
            usuarioServiceMock.Setup(s => s.RegistrarClienteAsync(usuario)).ReturnsAsync(new UsuarioDto
            {
                Id = 1,
                Nome = usuario.Nome,
                Email = usuario.Email,
                CPF = usuario.CPF
            });

            var controller = new UsuariosController(usuarioServiceMock.Object);


            // Action

            var result = await controller.RegistrarCliente(usuario);


            // Assert
            Assert.IsType<CreatedAtActionResult>(result);
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(1, ((UsuarioDto)createdResult.Value!).Id);
            Assert.Equal("Teste", ((UsuarioDto)createdResult.Value!).Nome);
            Assert.Equal("teste@mail.com", ((UsuarioDto)createdResult.Value!).Email);
            Assert.Equal("12345678900", ((UsuarioDto)createdResult.Value!).CPF);
        }

    }



}


        




