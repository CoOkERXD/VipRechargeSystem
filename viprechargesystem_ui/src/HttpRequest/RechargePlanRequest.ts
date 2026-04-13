import { IRecahrgePlanAdd } from "@/Interfaces/IRechargePlanAdd";
import axios from "./BaseAxios";

export const getRechargePlanRequest = async () =>{
    var result = await axios.get('RechargePlan', {});
    return result;
}

export const addRechargePlanRequest = async (recahrgePlanAdds: IRecahrgePlanAdd[]) =>{
    var result = await axios.post('RechargePlanAdd', recahrgePlanAdds);
    return result;
}