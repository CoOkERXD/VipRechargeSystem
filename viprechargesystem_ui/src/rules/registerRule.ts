import { getMemberByUserName } from '@/HttpRequest/MemberRequest'
import { required, minLength, helpers } from '@vuelidate/validators'

// 定义一个简单的手机号正则
const phoneRegex = /^(?:(?:\+|00)86)?1(?:(?:3[\d])|(?:4[5-79])|(?:5[0-35-9])|(?:6[5-7])|(?:7[0-8])|(?:8[\d])|(?:9[1589]))\d{8}$/
const phoneMessage = '请输入正确的手机号'

const validateGender = (gender: string) => {
  if (gender == '男' || gender == '女')
    return true
  return false
}

// const checkUserNameUnique = async (userName: string) => {
//     let user = await getMemberByUserName({ userName: userName })
//     if (user != null){
//         return false
//     }
//     return true
// }

export const rules = {
  userName: {
    required: helpers.withMessage('用户名不能为空', required),
    // isRegisted: helpers.withMessage('该用户名已被注册', checkUserNameUnique)
  },
  phone: {
    required: helpers.withMessage('手机号不能为空', required),
    isPhone: helpers.withMessage(phoneMessage, helpers.regex(phoneRegex))
  },
  password: {
    required: helpers.withMessage('密码不能为空', required),
    minLength: helpers.withMessage('密码不能少于6位', minLength(6))
  },
  storeName: {
    required: helpers.withMessage('店铺名称不能为空', required)
  },
  city: {
    required: helpers.withMessage('城市不能为空', required)
  },
  address: {
    required: helpers.withMessage('地址不能为空', required)
  }
}

export const rulesForStaff = {
  userName: {
    required: helpers.withMessage('用户名不能为空', required),
    // isRegisted: helpers.withMessage('该用户名已被注册', checkUserNameUnique)
  },
  phone: {
    required: helpers.withMessage('手机号不能为空', required),
    isPhone: helpers.withMessage(phoneMessage, helpers.regex(phoneRegex))
  },
  password: {
    required: helpers.withMessage('密码不能为空', required),
    minLength: helpers.withMessage('密码不能少于6位', minLength(6))
  },
  licenseKey: {
    required: helpers.withMessage('邀请码不能为空', required),
  }
}

export const rulesForMember = {
  userName: {
    required: helpers.withMessage('用户名不能为空', required),
    // isRegisted: helpers.withMessage('该用户名已被注册', checkUserNameUnique)
  },
  phone: {
    required: helpers.withMessage('手机号不能为空', required),
    isPhone: helpers.withMessage(phoneMessage, helpers.regex(phoneRegex))
  },
  name: {
    required: helpers.withMessage('密码不能为空', required),
  },
  gender: {
    required: helpers.withMessage('性别不能为空', required),
    isGender: helpers.withMessage('请输入正确的性别（男/女）', validateGender)
  }
}