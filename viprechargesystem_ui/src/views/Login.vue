<template>
    <div class="logo-pad">
        <img src="../../public/logo.png" alt="logo">
    </div>
    <div class="input-pad">
        <label for="">请输入账号：</label>
        <input v-model="userName" placeholder="请输入账号" type="text">
        <hr>
        <label for="">请输入密码：</label>
        <input v-model="password" placeholder="请输入密码" type="text">
        <hr>
    </div>
    <div class="login-button-pad">
        <button @click="onLogin({userName, password})">立即登录</button>
    </div>
    <div class="footer-pad">
        <span>没有账号？</span>
        <router-link to="/register">无账号立即注册</router-link>
    </div>
</template>

<script setup lang="ts">
import { onLoginInfo } from '@/HttpRequest/LoginRequest';
import { IHttpResponse } from '@/Interfaces/IHttpResponse';
import { ILoginDto } from '@/Interfaces/ILoginDto';
import { useUserStore } from '@/store/UserStrore';
import { ref } from 'vue';
import { useRouter } from 'vue-router';

const router = useRouter()
const userStore = useUserStore()
const userName = ref('')
const password = ref('')
const LoginDto = ref<ILoginDto>();

const onLogin = async (LoginDto: ILoginDto) => {
    const data = await onLoginInfo(LoginDto) as unknown as IHttpResponse;
    console.log(data);
    if (data.data == "账户名或密码错误"){
        alert(data.msg)
    }
    else{
        localStorage['token'] = data.data.token
        userStore.setUserId(data.data.id)
        userStore.setStoreId(data.data.storeId)
        userStore.setRoleId(data.data.role.id)
        // localStorage['UserId'] = data.data.id
        // localStorage['StoreId'] = data.data.storeId
        // GlobleUserId.value = data.data.id
        // GlobleStoreId.value = data.data.storeId
        // console.log(data.data);
        router.push('/vip')
    }
}
</script>

<style lang="scss" scoped>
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

.footer-pad {
    display: flex;
    justify-content: center;
    align-items: center;
    margin-top: 20px;

    span {
        font-size: 12px;
    }

    a {
        color: red;
        font-size: 15px;
        text-decoration: none;
    }
}
</style>