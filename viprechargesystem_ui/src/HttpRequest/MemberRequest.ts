import axios from "./BaseAxios"

export const getMembers = async (params:{page: number, take: number, searchText: string})=>{
    var result = await axios.get("Members", {params: params});
    return result;
}

export const getMemberById = async (params:{memberId: number}) => {
    var result = await axios.get("Member", { params: params });
    return result;
}

export const getMemberByUserName = async (params:{userName: string}) => {
    var result = await axios.get("MemberByUserName", { params: params });
    return result;
}

// export const getMembersByText = async (params:{page: number, take: number, searchText: string})=>{
//     var result = await axios.get("Member/GetMembers", {params: params});
//     return result.data;
// }