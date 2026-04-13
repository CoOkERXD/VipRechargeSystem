using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using VipRechargeSystem_Common.Consts;
using VipRechargeSystem_Common.Enums;
using VipRechargeSystem_Common.Md5Module;
using VipRechargeSystem_Core.Core;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.UserApp.Dtos;
using VipRechargeSystem_Service.UserApp.@interface;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Store> _storeRepository;
        private readonly IRepository<Image> _imageRepository;
        private readonly IRepository<UserRoleMapping> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<LicenseCode> _licenseRepository;
        private readonly VipRechargeSystemDbContext _context;
        private readonly IMapper _mapper;

        public UserService(IRepository<User> userRepository,
                           IRepository<Store> storeRepository,
                           IRepository<Image> imageRepository,
                           IRepository<UserRoleMapping> userRoleRepository,
                           IRepository<Role> roleRepository,
                           IRepository<LicenseCode> licenseRepository,
                           VipRechargeSystemDbContext context,
                           IMapper mapper)
        {
            this._userRepository = userRepository;
            this._storeRepository = storeRepository;
            this._imageRepository = imageRepository;
            this._userRoleRepository = userRoleRepository;
            this._roleRepository = roleRepository;
            this._licenseRepository = licenseRepository;
            this._context = context;
            this._mapper = mapper;
        }
        public async Task<UserWithRoleDto> GetUserRoleDtoAsync(long userId)
        {
            var user = await GetUserByIdAsync(userId);
            var role = (await GetRolesAsync(userId)).FirstOrDefault();
            var dto = new UserWithRoleDto()
            {
                RoleName = role.Name,
                UserName = user.UserName,
            };
            return dto;
        }
        public async Task<bool> CreateUserAsync(UserRegisterDto userRegisterDto, long storeId = 0)
        {
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                var user = await _userRepository.GetFirst(m => m.UserName == userRegisterDto.UserName).FirstOrDefaultAsync();
                if (user != null)
                {
                    return false;
                }
                var store = await _storeRepository.GetFirst(m => userRegisterDto.StoreName.Contains(m.Name) || m.Id == storeId).FirstOrDefaultAsync();
                if (store == null && userRegisterDto.UserRole == UserRoleEnum.Boss)
                {
                    Store newStore = new Store()
                    {
                        Address = userRegisterDto.Address,
                        City = userRegisterDto.City,
                        ContactName = userRegisterDto.UserName,
                        ContactPhone = userRegisterDto.Phone,
                        Guid = Guid.NewGuid().ToString(),
                        IsDeleted = false,
                        Name = userRegisterDto.StoreName,
                    };
                    store = await _storeRepository.AddAsync(newStore);
                }

                User userModl = new User()
                {
                    Guid = Guid.NewGuid().ToString(),
                    IsDeleted = false,
                    Password = userRegisterDto.Password.ToMd5(),
                    Phone = userRegisterDto.Phone,
                    UserName = userRegisterDto.UserName,
                    StoreId = store.Id,
                };
                var newUser = await _userRepository.AddAsync(userModl);
                _context.Attach(newUser);

                Image image = new Image()
                {
                    ImgUrl = "http://localhost:81/member.png",
                    IsDeleted = false,
                    OwnerId = newUser.Guid
                };
                var newImage = await _imageRepository.AddAsync(image);

                newUser.ImgId = newImage.Id;
                _context.Entry(newUser).Property(m => m.StoreId).IsModified = true;
                await _context.SaveChangesAsync();

                var role = await _roleRepository.GetFirst(m => m.Name == userRegisterDto.UserRole.ToString()).FirstOrDefaultAsync();
                UserRoleMapping mapping = new UserRoleMapping()
                {
                    IsDeleted = false,
                    UserId = newUser.Id,
                    RoleId = role.Id
                };
                await _userRoleRepository.AddAsync(mapping);
                transactionScope.Complete();
                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }
        public async Task<UserForMe> GetUserForAsync(long userId)
        {
            var user = await GetUserByIdAsync(userId);
            var image = await _imageRepository.GetFirst(m => m.Id == user.ImgId).FirstOrDefaultAsync();
            var dto = _mapper.Map<UserForMe>(user);
            dto.ImgUrl = image.ImgUrl;
            return dto;
        }
    }
}
