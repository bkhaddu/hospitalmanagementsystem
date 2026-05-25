using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WiproHospital.Models;

namespace WiproHospital.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    public IActionResult PatientLogin() => View("RoleLogin", new RoleLoginVm { Role = Roles.Patient });
    public IActionResult DoctorLogin() => View("RoleLogin", new RoleLoginVm { Role = Roles.Doctor });
    public IActionResult AdminLogin() => View("RoleLogin", new RoleLoginVm { Role = Roles.Admin });
    public IActionResult Register() => View(new RegisterVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RoleLogin(RoleLoginVm vm)
    {
        if (!ModelState.IsValid) return View("RoleLogin", vm);

        var user = await _userManager.FindByEmailAsync(vm.Email);
        if (user == null || !await _userManager.IsInRoleAsync(user, vm.Role))
        {
            ModelState.AddModelError(string.Empty, $"No {vm.Role} account found for these credentials.");
            return View("RoleLogin", vm);
        }

        var result = await _signInManager.PasswordSignInAsync(user, vm.Password, true, false);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View("RoleLogin", vm);
        }

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var exists = await _userManager.FindByEmailAsync(vm.Email);
        if (exists != null)
        {
            ModelState.AddModelError(string.Empty, "Email already registered.");
            return View(vm);
        }

        var user = new ApplicationUser
        {
            UserName = vm.Email,
            Email = vm.Email,
            FullName = vm.FullName,
            ExistingConditions = vm.ExistingConditions,
            Department = "General",
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors) ModelState.AddModelError(string.Empty, err.Description);
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, Roles.Patient);
        await _signInManager.SignInAsync(user, isPersistent: true);
        return RedirectToAction("Index", "PatientPortal");
    }
}
