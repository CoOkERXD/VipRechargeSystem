import { IChargeModel } from "@/Interfaces/IChargeModel";
import axios from "./BaseAxios";
import { ICardDeleteDto } from "@/Interfaces/ICardDeleteDto";
import { ICardUpdateDate } from "@/Interfaces/ICardUpdateDate";

export const getCardInfo = async (params:{memberId: number}) =>{
    var result = await axios.get('MemberCard', {params:params})
    return result;
}

export const updateCardInfo = async (ChargeModel:IChargeModel) =>{
    var result = await axios.post('Update', ChargeModel)
    return result;
}

export const deleteCardInfo = async (CardDeleteDto:ICardDeleteDto) =>{
    var result = await axios.post('Delete', CardDeleteDto)
    return result;
}

export const updateCardDateInfo = async (cardUpdateDate:ICardUpdateDate) =>{
    var result = await axios.post('UpdateDate', cardUpdateDate)
    return result;
}

// export const updateCardDebitInfo = async (ChargeModel:IChargeModel) =>{
//     var result = await axios.post('Debit', ChargeModel)
//     return result;
// }