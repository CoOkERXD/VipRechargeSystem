<template>
    <div v-if="registerType == null" class="chose-pad-container">
        <div class="pad-list">
            <div class="pad-container">
                <div class="icon-pad">
                    <span class="iconfont icon-dianjia"></span>
                </div>
                <div @click="onBoss()" class="detail-pad">
                    <span>成为店家</span>
                    <span class="iconfont icon-youjiantou"></span>
                </div>
            </div>
            <div class="pad-container">
                <div class="icon-pad">
                    <span class="iconfont icon-guyuanguanli"></span>
                </div>
                <div @click="onEmployee()" class="detail-pad">
                    <span>已有店家，成为员工</span>
                    <span class="iconfont icon-youjiantou"></span>
                </div>
            </div>
        </div>
    </div>
    <div v-else-if="registerType == RegisterType.Boss">
        <div class="logo-pad">
            <img src="../../public/logo.png" alt="logo">
        </div>
        <div class="input-pad">
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入手机号：</label>
                    <input v-model="phone" placeholder="请输入手机号" type="text" @blur="rule.phone.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in rule.phone.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入账号：</label>
                    <input v-model="userName" placeholder="请输入账号" type="text" @blur="rule.userName.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in rule.userName.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                    <!-- <span v-if="rule.userName.isRegisted.$error">
                        {{ rule.userName.isRegisted.$message }}
                    </span> -->
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入密码：</label>
                    <input v-model="password" placeholder="请输入密码" type="password" @blur="rule.password.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in rule.password.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入店铺名称：</label>
                    <input v-model="storeName" placeholder="请输入店铺名称：" type="text" @blur="rule.storeName.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in rule.storeName.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入店铺所在城市：</label>
                    <input v-model="city" placeholder="请输入店铺所在城市" type="text" @blur="rule.city.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in rule.city.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入店铺详细地址：</label>
                    <input v-model="address" placeholder="请输入店铺详细地址" type="text" @blur="rule.address.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in rule.address.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
        </div>
        <div class="login-button-pad">
            <button @click="onRegister">立即注册</button>
        </div>
    </div>
    <div v-else-if="registerType == RegisterType.employee">
        <div class="logo-pad">
            <img src="../../public/logo.png" alt="logo">
        </div>
        <div class="input-pad">
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入手机号：</label>
                    <input v-model="phone" placeholder="请输入手机号" type="text" @blur="ruleStaff.phone.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in ruleStaff.phone.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入用户名：</label>
                    <input v-model="userName" placeholder="请输入用户名" type="text" @blur="ruleStaff.userName.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in ruleStaff.userName.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入密码：</label>
                    <input v-model="password" placeholder="请输入密码" type="text" @blur="ruleStaff.password.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in ruleStaff.password.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
            <div class="detail-input-pad-container">
                <div class="detail-input-pad">
                    <label for="">请输入邀请码：</label>
                    <input v-model="licenseKey" placeholder="请输入邀请码" type="text" @blur="ruleStaff.licenseKey.$touch()">
                </div>
                <div class="error-pad">
                    <span v-for="(error, index) in ruleStaff.licenseKey.$errors" :key="index">
                        {{ error.$message }}
                    </span>
                </div>
                <hr>
            </div>
        </div>
        <div class="login-button-pad">
            <button @click="onRegister">立即注册</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { RegisterType } from '@/enums/RegisterType';
import { UserRoleEnum } from '@/enums/UserRoleEnum';
import { createStaff, createUser } from '@/HttpRequest/UserRequest';
import { IUserRegister } from '@/Interfaces/IUserRegister';
import { rules, rulesForStaff } from '@/rules/registerRule';
import useVuelidate from '@vuelidate/core';
import { onMounted, ref } from 'vue';
import { useRouter } from 'vue-router';

const userName = ref('')
const phone = ref('')
const password = ref('')
const storeName = ref('')
const city = ref('')
const address = ref('')
const licenseKey = ref('')

const rule = useVuelidate(rules, { userName, phone, password, storeName, city, address })
const ruleStaff = useVuelidate(rulesForStaff, { userName, phone, password, licenseKey })
const router = useRouter()

const registerType = ref<RegisterType>()
const userRole = ref<UserRoleEnum>()
const newUser = ref<IUserRegister>({} as IUserRegister)

const onBoss = () => {
    registerType.value = RegisterType.Boss
    userRole.value = UserRoleEnum.Boss
}

const onEmployee = () => {
    registerType.value = RegisterType.employee
    userRole.value = UserRoleEnum.Staff
}

const onRegister = async () => {
    let isOK = await rule.value.$validate() || await ruleStaff.value.$validate()
    console.log(isOK);
    if (isOK) {
        newUser.value.address = address.value
        newUser.value.city = city.value
        newUser.value.password = password.value
        newUser.value.phone = phone.value
        newUser.value.storeName = storeName.value
        newUser.value.userName = userName.value
        newUser.value.licenseKey = licenseKey.value
        newUser.value.userRole = userRole.value ?? UserRoleEnum.Staff
        let result: boolean = false
        if (userRole.value == UserRoleEnum.Boss) {
            result = await createUser(newUser.value) as unknown as boolean
        } else {
            result = await createStaff(newUser.value) as unknown as boolean
        }
        if (result) {
            alert('注册成功')
            router.push('login')
        } else {
            alert('用户已存在或失败')
        }
    }
}

onMounted(async () => {
})
</script>

<style lang="scss" scoped>
.chose-pad-container {
    display: flex;
    // justify-content: center;
    align-items: center;
    margin-top: 0%;
    // background-color: whitesmoke;
}

.pad-list {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    width: 100%;
    // width: 50%;
}

.pad-container {
    display: flex;
    padding: 10% 0% 10% 0%;
    width: 95%;
}

.icon-pad {
    display: flex;
    background-color: #ccc;
    padding: 5%;
    border: 1px solid #ccc;
    border-radius: 50px 0px 0px 50px;

    span {
        font-size: 100px;
    }
}

.detail-pad {
    display: flex;
    align-items: center;
    // justify-content: space-between;
    justify-content: center;
    width: 100%;
    border: 1px solid #ccc;
    border-radius: 0px 50px 50px 0px;

    span {
        font-size: 20px;
    }

    span:nth-child(2) {
        position: absolute;
        right: 5%;
    }
}

.icon-pad:hover {
    background-color: #ccc;
    color: green;
}

.logo-pad {
    display: flex;
    justify-content: center;
    align-items: center;
    margin-top: 10%;
    margin-bottom: 10%;

    img {
        height: 25%;
        width: 25%;
    }
}

.input-pad {
    justify-content: center;
    align-items: center;

    label {
        margin: 0px 10px 10px 10px;
        color: #9e9999;
    }

    input {
        border: none;
        outline: none;

        &::placeholder {
            color: #ccc;
        }
    }

    hr {
        border: none;
        width: 95%;
        height: 1px;
        margin-top: 5%;
        background-color: #ccc;
    }
}

.detail-input-pad-container {
    display: flex;
    flex-direction: column;
}

.login-button-pad {
    display: flex;
    justify-content: center;
    align-items: center;

    button {
        border: 0px 1px 1px 0px solid black;
        background-color: rgb(4, 214, 4);
        padding: 10px 50px 10px 50px;
        width: 80%;
        border-radius: 20px;
        margin-top: 30px;
        color: white;
    }
}

.icon-dianjia {
    color: green;
}

.icon-guyuanguanli {
    color: green;
}

.error-pad {
    display: flex;
    flex-direction: column;

    span {
        display: flex;
        color: red;
        margin: 3% 0% 0% 3%;
        font-size: small;
    }
}

.error {
    display: flex;
    color: red;
    margin: 3% 0% 0% 3%;
    font-size: small;
}
</style>