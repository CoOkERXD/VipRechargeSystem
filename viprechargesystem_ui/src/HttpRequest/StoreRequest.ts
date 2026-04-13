import { IChargeModel } from "@/Interfaces/IChargeModel";
import axios from "./BaseAxios";

export const getStore = async () =>{
    var result = await axios.get('Store');
    return result;
}