<template>
    <div class="container">
        <div class="input-contaner" v-for="(rechargeModel, index) in rechargeModels" :key="index">
            <div class="input-pad">
                <div class="input-detail-pad">
                    <span>充值金额</span>
                    <input v-model="rechargeModel.chargeMoney" @blur="rule.rechargeModels[index]?.chargeMoney?.$touch()"
                        type="text">
                </div>
                <span v-if="rule.rechargeModels[index]?.chargeMoney?.$error" class="error">
                    {{ rule.rechargeModels[index]?.chargeMoney?.$errors[0]?.$message }}
                </span>
            </div>
            <div class="input-pad">
                <div class="input-detail-pad">
                    <span>充值次数</span>
                    <input v-model="rechargeModel.times" @blur="rule.rechargeModels[index]?.times?.$touch()" type="text">
                </div>
                <span v-if="rule.rechargeModels[index]?.times?.$error" class="error">
                    {{ rule.rechargeModels[index]?.times?.$errors[0]?.$message }}
                </span>
            </div>
            <div class="btn-pad">
                <span @click="onPush" class="iconfont icon-tianjia"></span>
                <span @click="onPop(index)" class="iconfont icon-shanchu"></span>
            </div>
        </div>
        <div class="sub-btn-pad">
            <button @click="onSub">提交</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { addRechargePlanRequest, getRechargePlanRequest } from '@/HttpRequest/RechargePlanRequest';
import { IRecahrgePlanAdd } from '@/Interfaces/IRechargePlanAdd';
import { IRechargePlanDto } from '@/Interfaces/IRechargePlanDto';
import { rules } from '@/rules/addPlanRule';
import useVuelidate from '@vuelidate/core';
import { onMounted, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';

const route = useRoute()
const router = useRouter()

const storeId = ref<number | null>()

const rechargeModels = ref<IRecahrgePlanAdd[]>([])
const plans = ref<IRechargePlanDto[]>([])

const createModelItem = () => {
    return {
        guid: '',
        chargeMoney: null,
        times: null,
        storeId: storeId.value
    } as IRecahrgePlanAdd
}

const rule = useVuelidate(rules, { rechargeModels: rechargeModels })

const onPush = () => {
    // rechargeModels.value.push({} as IRecahrgePlanAdd)
    rechargeModels.value = [...rechargeModels.value, createModelItem()]
    rules.rechargeModels.push()
    // console.log(rechargeModels.value.length);
}

const onPop = (index: number) => {
    if (rechargeModels.value.length <= 1) {
        alert('必须有一个充值计划')
        return null
    }
    rechargeModels.value.splice(index, 1)
    console.log(rechargeModels.value.length);
}

const onSub = async () => {
    const isOK = await rule.value.$validate()
    // console.log(isOK);
    // console.log(storeId.value);
    // console.log(rechargeModels.value);
    if (isOK){
        const result = await addRechargePlanRequest(rechargeModels.value)
        if (result){
            alert('成功')
            router.push('addcard')
        }else{
            alert('发生错误')
        }
    }
}

onMounted(async () => {
    storeId.value = +(route.query.storeId ?? 0)
    // rechargeModels.value = [createModelItem()]
    rechargeModels.value = await getRechargePlanRequest() as unknown as IRecahrgePlanAdd[]
    console.log(rechargeModels.value);
})
</script>

<style lang="scss" scoped>
.container {
    display: flex;
    flex-direction: column;
    margin-bottom: 20%;
}

.input-contaner {
    display: flex;
    flex-direction: column;
    margin: 10%;
}


.input-pad {}

.input-detail-pad {
    display: flex;
    margin-bottom: 5%;
    justify-content: center;

    span {
        border: 3px solid #167ccb;
        background-color: #167ccb;
        color: white;
        font-weight: bold;
        border-right: none;
        border-radius: 15px 0px 0px 15px;
        font-size: 15px;
        padding: 5%;
    }

    input {
        border: 3px solid #167ccb;
        border-left: none;
        border-radius: 0px 15px 15px 0px;
        outline: none;
        font-size: 15px;
    }
}

.btn-pad {
    display: flex;
    width: 100%;
    margin-top: 5%;
    justify-content: space-between;
}

.icon-tianjia {
    font-size: 30px;
    color: green;
}

.icon-shanchu {
    font-size: 30px;
    color: red;
}

.sub-btn-pad {
    display: flex;
    justify-content: center;

    button {
        border: none;
        border-radius: 25px;
        padding: 2%;
        width: 80%;
        font-size: 20px;
        color: white;
        background-color: green;
    }
}

.error {
    display: flex;
    color: red;
    font-size: small;
    margin-left: 5%;
    margin-bottom: 5%;
}
</style>