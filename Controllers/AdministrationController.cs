namespace Afrodite.Controllers
{
    public class AdministrationController : Controller
    {
        // Trường private readonly để lưu trữ instance của RoleManager
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<Users> _userManager;

        // Hàm khởi tạo nhận một instance của RoleManager làm tham số
        public AdministrationController(RoleManager<IdentityRole> roleManager, UserManager<Users> userManager)
        {
            // Gán giá trị của tham số roleManager cho trường _roleManager
            _roleManager = roleManager;
            _userManager = userManager;
        }

//________________________________________________________________________
        // Hành động GET để tạo mới một vai trò
        [Authorize( Roles = "AdminTổng" )]
        [HttpGet]
        public IActionResult CreateRole()
        {
            // Trả về view CreateRole
            return View();
        }

        // Hành động POST để tạo mới một vai trò
        [Authorize( Roles = "AdminTổng" )]
        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleDto roleModel)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem vai trò đã tồn tại chưa
                bool roleExists = await _roleManager.RoleExistsAsync(roleModel?.RoleName);
                if (roleExists)
                {
                    // Nếu vai trò đã tồn tại, thêm lỗi vào ModelState
                    ModelState.AddModelError("", "Vai trò đã tồn tại");
                }
                else
                {
                    // Tạo mới vai trò
                    // Chỉ cần chỉ định tên vai trò duy nhất để tạo mới một vai trò
                    IdentityRole identityRole = new IdentityRole
                    {
                        Name = roleModel?.RoleName
                    };

                    // Lưu vai trò vào bảng AspNetRoles
                    IdentityResult result = await _roleManager.CreateAsync(identityRole);

                    if (result.Succeeded)
                    {
                        // Nếu tạo mới thành công, chuyển hướng đến trang chủ
                        return RedirectToAction("Index", "Home");
                    }

                    foreach (IdentityError error in result.Errors)
                    {
                        // Thêm lỗi vào ModelState
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            // Trả về view CreateRole với model
            return View(roleModel);
        }

//________________________________________________________________________
//
        // Hành động GET để liệt kê các vai trò
        [Authorize( Roles = "AdminTổng" )]
        [HttpGet]
        public async Task<IActionResult> ListRoles()
        {
            // Lấy danh sách các vai trò từ database
            List<IdentityRole> roles = await _roleManager.Roles.ToListAsync();
            // Trả về view ListRoles với danh sách các vai trò
            return View(roles);
        }

//________________________________________________________________________
//
        // Hành động GET để chỉnh sửa một vai trò
        [Authorize( Roles = "AdminTổng" )]
        [HttpGet]
        public async Task<IActionResult> EditRole(string roleId)
        {
            // Lấy thông tin vai trò từ database
            IdentityRole role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                // Xử lý trường hợp không tìm thấy vai trò
                return View("Error");
            }

            // Tạo mới một instance của EditRoleViewModel từ dữ liệu lấy từ database
            var model = new EditRoleDto
            {
                Id = role.Id,
                RoleName = role.Name,
                Users = new List<string>()
                // Bạn có thể thêm các thuộc tính khác nếu cần
            };
            
            foreach (var user in _userManager.Users.ToList())
            {
                // If the user is in this role, add the username to
                // Users property of EditRoleViewModel. 
                // This model object is then passed to the view for display
                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    model.Users.Add(user.UserName);
                }
            }
            // Trả về view EditRole với model
            return View(model);
        }
//________________________________________________________________________________________
        [Authorize( Roles = "AdminTổng" )]
        [HttpPost]
        public async Task<IActionResult> EditRole(EditRoleDto model)
        {
            // Kiểm tra xem model có chứa dữ liệu không
            if (ModelState.IsValid)
            {
                // Lấy thông tin vai trò từ database
                IdentityRole role = await _roleManager.FindByIdAsync(model.Id);
                if (role == null)
                {
                    // Xử lý trường hợp không tìm thấy vai trò
                    ViewBag.ErrorMessage = $"Role với ID = {model.Id} không tìm thấy ";
                    return View("NotFound");
                }
                else
                {
                    role.Name = model.RoleName;

                    var result = await _roleManager.UpdateAsync(role);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("ListRoles");
                    }
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(model);
                }
            }
            return BadRequest("An error occurred while updating.");
        }

        [Authorize( Roles = "AdminTổng" )]
        [HttpPost]
        public async Task<IActionResult> DeleteRole(string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role với ID = {roleId} không tìm thấy ";
                return View("NotFound");
            }

            // Prevent deletion of "AdminTổng" role
            if (role.Name == "AdminTổng")
            {
                ModelState.AddModelError("", "Cannot delete the AdminTổng role.");
                return View("ListRoles", await _roleManager.Roles.ToListAsync());
            }

            var result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
            {
                return RedirectToAction("ListRoles");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View("ListRoles", await _roleManager.Roles.ToListAsync());
        }
//________________________________________________________________________________________
        [HttpGet]
        [Authorize( Roles = "AdminTổng" )]
        public async Task<IActionResult> EditUsersInRole(string roleId)
        {
            ViewBag.roleId = roleId;
            var role = await _roleManager.FindByIdAsync(roleId);
            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role với ID = {roleId} không tìm thấy ";
                return View("NotFound");
            }

            ViewBag.RollName = role.Name;
            var model = new List<UserRoleDto>();

            foreach (var user in _userManager.Users.ToList())
            {
                var userRoleDtos = new UserRoleDto
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                };

                if (await _userManager.IsInRoleAsync(user, role.Name))
                {
                    userRoleDtos.IsSelected = true;
                }
                else
                {
                    userRoleDtos.IsSelected = false;
                }
                model.Add(userRoleDtos);
            }
            return View(model);
//________________________________________________________________________________________
        }
        [HttpPost]
        [Authorize( Roles = "AdminTổng" )]
        public async Task<IActionResult> EditUsersInRole(List<UserRoleDto> model, string roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId);

            if (role == null)
            {
                ViewBag.ErrorMessage = $"Role với Id là {roleId} không thể tìm thấy!";
            }

            for (int i = 0; i < model.Count; i++)
            {
                var user = await _userManager.FindByIdAsync(model[i].UserId);
                IdentityResult? result ; 
                if (model[i].IsSelected &&! (await _userManager.IsInRoleAsync(user, role.Name)))
                {
                    result = await _userManager.AddToRoleAsync (user, role.Name);
                }
                else if (!model[i].IsSelected && await _userManager.IsInRoleAsync(user, role.Name))
                {
                    result = await _userManager.RemoveFromRoleAsync(user, role.Name);
                }
                else 
                {
                    continue;
                }

                if (result.Succeeded)
                {
                    if (i < (model.Count - 1))
                    {
                        continue;
                    }
                    else 
                    return RedirectToAction("EditRole",new {roleId = roleId});
                }
            }
            return BadRequest("An error occurred while updating user roles.");
        }
//__________________________________________________________________________________________
        [HttpGet]
        [Authorize( Roles = "AdminTổng" )]
        public IActionResult ListUsers()
        {
            var users = _userManager.Users;
            return View(users);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> EditUser(string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User với Id là {UserId} không thể tìm thấy!";
                return View("Not Found");
            } 
            
                var userClaims = await _userManager.GetClaimsAsync(user);
                var userRoles = await _userManager.GetRolesAsync(user);
                var model = new EditUserDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Address = user.Address,
                    Claims = userClaims.Select(c => c.Value).ToList(),
                    Roles = userRoles
                };
                return View(model);
        }
//________________________________________________________________________________________
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> EditUser(EditUserDto model)
        {
            //First Fetch the User by Id from the database
            var user = await _userManager.FindByIdAsync(model.Id);

            //Check if the User Exists in the database
            if (user == null)
            {
                //If the User does not exists in the database, then return Not Found Error View
                ViewBag.ErrorMessage = $"User with Id = {model.Id} cannot be found";
                return View("NotFound");
            }
            else
            {
                //If the User Exists, then proceed and update the data
                //Populate the user instance with the data from EditUserViewModel
                user.FullName = model.FullName;
                user.Email =model.Email;
                user.Address = model.Address;

                //UpdateAsync Method will update the user data in the AspNetUsers Identity table
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    //Once user data updated redirect to the ListUsers view
                    return RedirectToAction("ListUsers");
                }
                else
                {
                    //In case any error, stay in the same view and show the model validation error
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }

                return View(model);
            }
        }
//______________________________________________________________________________
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> DeleteUser(string UserId)
        {
            //First Fetch the User you want to Delete
            var user = await _userManager.FindByIdAsync(UserId);

            if (user == null)
            {
                // Handle the case where the user wasn't found
                ViewBag.ErrorMessage = $"User with Id = {UserId} cannot be found";
                return View("NotFound");
            }

            // Prevent deletion of "AdminTổng" user
            if (await _userManager.IsInRoleAsync(user, "AdminTổng"))
            {
                ModelState.AddModelError("", "Cannot delete the AdminTổng user.");
                return View("ListUsers");
            }

            //Delete the User Using DeleteAsync Method of UserManager Service
            var result = await _userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                // Handle a successful delete
                return RedirectToAction("ListUsers");
            }
            else
            {
                // Handle failure
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return View("ListUsers");
        }
        [HttpGet]
        [Authorize( Roles = "AdminTổng" )]
        public async Task<IActionResult> ManageUserRoles(string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User với Id = {UserId} không tìm thấy";
                return View("NotFound");
            }
            ViewBag.UserId = UserId;
            ViewBag.UserName = user.UserName;
            var model = new List<EditUserRolesDto>();
            foreach (var role in await _roleManager.Roles.ToListAsync())
            {
                var userEditUserRolesDto = new EditUserRolesDto
                {
                    RoleId = role.Id,
                    RoleName = role.Name
                };
                if (await _userManager.IsInRoleAsync(user, "AdminTổng"))
                {
                    userEditUserRolesDto.IsSelected = true;
                }
                else 
                {
                    userEditUserRolesDto.IsSelected = false;
                }
                model.Add(userEditUserRolesDto);
            }
            return View(model);
        }
        [HttpPost]
        [Authorize( Roles = "AdminTổng")]
        public async Task<IActionResult> ManageUserRoles(List<EditUserRolesDto> model, string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with Id = {UserId} cannot be found";
                return View("NotFound");
            }
            //fetch the list of roles the specified user belongs to
            var roles = await _userManager.GetRolesAsync(user);
            //Then remove all the assigned roles for this user
            var result = await _userManager.RemoveFromRolesAsync(user, roles);
            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Cannot remove user existing roles");
                return View(model);
            }
            List<string> RolesToBeAssigned = model.Where(x => x.IsSelected).Select(y => y.RoleName).ToList();
            //If At least 1 Role is assigned, Any Method will return true
            if (RolesToBeAssigned.Any())
            {
                //add a user to multiple roles simultaneously
                result = await _userManager.AddToRolesAsync(user, RolesToBeAssigned);
                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", "Cannot Add Selected Roles to User");
                    return View(model);
                }
            }
            return RedirectToAction("EditUser", new { UserId = UserId });
        }
//________________________________________________________________________________________
        [HttpGet]
        [Authorize (Roles = "AdminTổng")]
        [Authorize (Policy = "")]
        public async Task<IActionResult> ManageUserClaims (string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with Id = {UserId} cannot be found";
                return View("NotFound");
            }
            ViewBag.UserName = user.UserName;
            var model = new UserClaimsStoreDto
            {
                UserId = UserId
            };
            var existingUserClaims = await _userManager.GetClaimsAsync(user);
            foreach (Claim claim in ClaimStore.GetAllClaims())
            {
                UserClaimDto userClaim = new UserClaimDto
                {
                    ClaimType = claim.Type
                };
                if (existingUserClaims.Any(c => c.Type == claim.Type))
                {
                    userClaim.IsSelected = true;
                }
                model.Claims.Add(userClaim);
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> ManageUserClaims(UserClaimsStoreDto model)
        {
            //First fetch the User Details
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                ViewBag.ErrorMessage = $"User with Id = {model.UserId} cannot be found";
                return View("NotFound");
            }

            // Get all the user existing claims and delete them
            var claims = await _userManager.GetClaimsAsync(user);
            var result = await _userManager.RemoveClaimsAsync(user, claims);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Cannot remove user existing claims");
                return View(model);
            }

            // Add all the claims that are selected on the UI
            var AllSelectedClaims = model.Claims.Where(c => c.IsSelected)
                        .Select(c => new Claim(c.ClaimType, c.ClaimType))
                        .ToList();

            //If At least 1 Claim is assigned, Any Method will return true
            if (AllSelectedClaims.Any())
            {
                //add a user to multiple claims simultaneously
                result = await _userManager.AddClaimsAsync(user, AllSelectedClaims);

                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", "Cannot add selected claims to user");
                    return View(model);
                }
            }

            return RedirectToAction("EditUser", new { UserId = model.UserId });
        }
    }
}
//________________________________________________________________________________________
