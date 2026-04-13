import { helpers, required } from "@vuelidate/validators";

const validateNumber = (val: any) => {
    const num = Number(val);
    // console.log(!isNaN(num) && num > 0);
    return !isNaN(num) && num >= 0;
};

export const rules = {
    rechargeModels: [{
        chargeMoney: {
            isValidate: helpers.withMessage('请输入正确的数值', validateNumber)
        },
        times: {
            isValidate: helpers.withMessage('请输入正确的数值', validateNumber)
        }
    }]
};