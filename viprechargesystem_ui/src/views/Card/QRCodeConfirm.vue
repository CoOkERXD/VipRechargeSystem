<template>
    <!-- {{ parsedData }} -->
    <div class="container">
        <div class="input-pad-list">
            <div class="input-pad-container">
                <div class="input-pad">
                    <span>请输入用户名：</span>
                    <input v-model="userName" placeholder="请输入用户名" type="text" @blur="rule.userName.$touch()">
                </div>
                <span v-for="(error, index) in rule.userName.$errors" :key="index" class="error">
                    {{ error.$message }}
                </span>
                <hr>
            </div>
            <div class="input-pad-container">
                <div class="input-pad">
                    <span>请输入姓名：</span>
                    <input v-model="name" placeholder="请输入姓名" type="text" @blur="rule.name.$touch()">
                </div>
                <span v-for="(error, index) in rule.name.$errors" :key="index" class="error">
                    {{ error.$message }}
                </span>
                <hr>
            </div>
            <div class="input-pad-container">
                <div class="input-pad">
                    <span>请输入电话：</span>
                    <input v-model="phone" placeholder="请输入电话" type="text" @blur="rule.phone.$touch()">
                </div>
                <span v-for="(error, index) in rule.phone.$errors" :key="index" class="error">
                    {{ error.$message }}
                </span>
                <hr>
            </div>
            <div class="input-pad-container">
                <div class="input-pad">
                    <span>请输入性别：</span>
                    <input v-model="gender" placeholder="请输入性别" type="text" @blur="rule.gender.$touch()">
                </div>
                <span v-for="(error, index) in rule.gender.$errors" :key="index" class="error">
                    {{ error.$message }}
                </span>
                <hr>
            </div>
        </div>
        <div class="btn-pad">
            <button @click="onConfirm">确认</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { onMounted, ref, } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { IRegisterMemberModel } from '@/Interfaces/IRegisterMemberModel';
import { createMember } from '@/HttpRequest/MemberRegisterRequest';
import useVuelidate from '@vuelidate/core';
import { rulesForMember } from '@/rules/registerRule';
// import { GlobleStoreId } from '@/GlobalValue/GlobalValue';

const route = useRoute()
const router = useRouter()
const cardInsert = ref<IRegisterMemberModel>({} as IRegisterMemberModel)
const data: string = route.query.data as string
const userName = ref<string>('')
const name = ref<string>('')
const phone = ref<string>('')
const gender = ref<string>('')
const rule = useVuelidate(rulesForMember, { userName, name, phone, gender })
const decodedStr = decodeURIComponent(data);
const parsedData = JSON.parse(decodedStr);
const onConfirm = async () => {
    cardInsert.value.expirationTime = parsedData.ExpirationTime
    cardInsert.value.times = parsedData.Times
    cardInsert.value.money = parsedData.Money
    cardInsert.value.userId = parsedData.UserId
    cardInsert.value.userName = userName.value
    cardInsert.value.name = name.value
    cardInsert.value.phone = phone.value
    cardInsert.value.gender = gender.value
    cardInsert.value.storeId = parsedData.StoreId
    console.log(cardInsert.value);
    var canRegiste = await rule.value.$validate()
    if (canRegiste) {
        var isOK = await createMember(cardInsert.value)
        if (isOK) {
            router.push('chargesuccess')
        }
        else {
            alert("用户已存在或发生错误")
        }
    }
    else{
        alert('请输入正确的用户信息')
    }
}

onMounted(async () => {
})
</script>

<style lang="scss" scoped>
.container {
    display: flex;
    flex-direction: column;
}

.input-pad-list {
    display: flex;
    flex-direction: column;
    margin: 10% 3% 0 3%;
}

.input-pad-container {
    display: flex;
    flex-direction: column;
    margin: 10px;

    hr {
        height: 0px;
        width: 100%;
        margin-top: 15px;
    }
}

.input-pad {
    display: flex;
    justify-content: left;
    align-items: center;

    span {
        color: #9e9999;
    }

    input {
        border: none;
        font-size: 15px;
        outline: none;

        &::placeholder {
            color: #ccc;
            line-height: 26px;
            height: 26px;
        }
    }
}

.btn-pad {
    display: flex;
    justify-content: center;
    align-items: center;

    button {
        border: none;
        border-radius: 10px;
        background-color: green;
        color: white;
        padding: 10px;
        width: 90%;
        margin-top: 30px;
    }
}

.error {
    display: flex;
    color: red;
    font-size: small;
}
</style>