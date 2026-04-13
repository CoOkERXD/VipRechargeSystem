import axios from "./BaseAxios";

export const generateLicense = async () => {
    var result = await axios.get('LicenseGenerate')
    return result
}