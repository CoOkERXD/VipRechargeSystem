import axios from "./BaseAxios";

export const getTodayIncomeAsync = async (params: { date: Date }) => {
    var result = axios.get('TodayIncome', { params: params })
    return result;
}