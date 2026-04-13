import { ICreateQRCode } from "@/Interfaces/ICreateQRCode";
import axios from "./BaseAxios";

export const getQRCode = async (createQRCodeDto: ICreateQRCode) => {
    var result = await axios.post('QRCode', createQRCodeDto);
    return result;
}