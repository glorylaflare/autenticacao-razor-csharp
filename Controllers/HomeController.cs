using System.Diagnostics;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using TelaDeLogin.Dtos;
using TelaDeLogin.Models;
using TelaDeLogin.Services.Implementations;
using TelaDeLogin.Services.Interfaces;
using TelaDeLogin.ViewModels;

namespace TelaDeLogin.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly IAuthService _authService;

    public HomeController(ILogger<HomeController> logger, IUserService userService,  IMapper mapper, IAuthService authService)
    {
        _logger = logger;
        _userService = userService;
        _mapper = mapper;
        _authService = authService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost, ActionName("Index")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogError("Model is invalid");
            return View(model);
        }

        try
        {
            var dto = _mapper.Map<UserReadDto>(model);
            var user = await _userService.ValidateAsync(dto);
            
            if (user == null)
            {
                _logger.LogError("User not found");
                ModelState.AddModelError(String.Empty, "Email or Password is incorrect.");
                return View(model);
            }
            
            _logger.LogInformation($"User {user.Email} logged in with {user.Password}.");

            await _authService.AuthenticateUserAsync(user);
            
            TempData["SuccessMessage"] = "Login realizado com sucesso!";
            return RedirectToAction(nameof(Index), "User");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return View(model);
        }
    }
    
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost, ActionName("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(UserCreateViewModel model)
    {
        _logger.LogInformation("Creating an User");
        
        if (!ModelState.IsValid)
        {
            _logger.LogError("Model is invalid");
            return View(model);
        }

        try
        {
            var dto = _mapper.Map<UserCreateDto>(model);
            await _userService.CreateAccountAsync(dto);
            TempData["SuccessMessage"] = "User created successfully!";;
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user.");
            return View(model);
        }
    }
    
    public IActionResult Forgot()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}