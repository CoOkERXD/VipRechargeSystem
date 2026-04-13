import axios from "./BaseAxios";
import { ILoginDto } from "../Interfaces/ILoginDto";

export const onLoginInfo = async (LoginDto:ILoginDto) => {
    var result = await axios.post("Login", LoginDto);
    return result;
} 