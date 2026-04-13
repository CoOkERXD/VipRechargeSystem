using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Service.UserApp.Dtos;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService
    {
        public async Task<UserDto> GetUserDtoAsync(LoginDto dto)
        {
            var user = await CheckLoginAsync(dto);
            if (user == null)
            {
                return null;
            }
            var img = await GetImageAsync(user.Guid);
            var store = await GetStoreAsync(user.StoreId);
            var role = (await GetRolesAsync(user.Id)).FirstOrDefault();
            var userDto = _mapper.Map<UserDto>(user);
            userDto.ImgUrl = img.ImgUrl;
            userDto.StoreId = store.Id;
            userDto.StoreName = store.Name;
            userDto.Role = role;
            userDto.StoreGuid = store.Guid;
            return userDto;
        }
    }
}
