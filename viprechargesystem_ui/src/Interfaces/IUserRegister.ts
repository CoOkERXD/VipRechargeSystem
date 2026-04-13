import { UserRoleEnum } from "@/enums/UserRoleEnum";

export interface IUserRegister{
    userName: string,
    password: string,
    phone: string,
    licenseKey: string,
    storeName: string,
    city: string,
    address: string,
    userRole: UserRoleEnum
}