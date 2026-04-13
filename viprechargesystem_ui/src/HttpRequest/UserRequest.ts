import { IUserRegister } from "@/Interfaces/IUserRegister";
import axios from "./BaseAxios";

export const getUserRole = async (params: { userId: number | null | undefined }) => {
    var result = await axios.get('UserWithRole', { params: params })
    return result;
}

export const createUser = async (userRegister: IUserRegister) => {
    var result = await axios.post('UserCreate', userRegister)
    return result;
}

export const createStaff = async (userRegister: IUserRegister) => {
    var result = await axios.post('StaffCreate', userRegister)
    return result;
}

export const getUser = async (params: { userId: number }) => {
    var result = await axios.get('User', { params: params })
    return result;
}