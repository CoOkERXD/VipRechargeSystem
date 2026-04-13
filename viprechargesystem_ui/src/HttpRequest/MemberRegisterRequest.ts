import { IRegisterMemberModel } from "@/Interfaces/IRegisterMemberModel";
import axios from "./BaseAxios";

export const createMember = async (CardInsert: IRegisterMemberModel) => {
    var result = await axios.post('MemberRegister',CardInsert)
    return result;
}