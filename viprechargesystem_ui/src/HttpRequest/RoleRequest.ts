import axios from "./BaseAxios";

export const getRoleByUserId = async (params:{userId: number}) => {
    var result = await axios.get('RoleByUserId', {params:params})
    return result
}

export const getRoleByRoleId = async (params:{roleId: number}) => {
    var result = await axios.get('RoleByRoleId', {params:params})
    return result
}