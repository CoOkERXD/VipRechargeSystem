import axios from "./BaseAxios";

export const getWriteOffDto = async (params:{page:number, take:number}) =>{
    var result = await axios.get("WriteOff", {params:params})
    return result;
}

export const getCardWriteOffDto = async (paramas:{memberId: number, startTime: Date | null | undefined, endTime: Date | null | undefined, page:number, take:number}) =>{
    var result = await axios.get("CardWriteOff", {params:paramas})
    return result;
}