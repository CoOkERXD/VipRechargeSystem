<template>
    <div class="header-img-pad-container">
        <div class="header-img-pad">
            <span>{{ store?.name }}</span>
        </div>
    </div>
    <div class="pay-pad-container">
        <span>选择充值</span>
        <div class="card-input-list">
            <div :class="{
                'card-input-item': true,
                'card-input-item-selected': rechargePlan.isSelected
            }" v-for="rechargePlan in rechargePlans" :key="rechargePlan.id" @click="onSelected(rechargePlan.id)">
                <span v-if="rechargePlan.chargeMoney != null">充{{ rechargePlan.chargeMoney }}元</span>
                <span v-if="rechargePlan.times != null">{{ rechargePlan.times }}次</span>
            </div>
        </div>
        <div class="card-time-pad">
            <span>截止时间</span>
            <input v-model="expirationTime" type="date">
        </div>
        <div class="btn-pad">
            <button @click="onCreat()">确认</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue';
import { IRechargePlanDto } from '@/Interfaces/IRechargePlanDto';
import { getRechargePlanRequest } from '@/HttpRequest/RechargePlanRequest';
import { IStore } from '@/Interfaces/IStore';
import { getStore } from '@/HttpRequest/StoreRequest';
import { IRegisterMemberModel } from '@/Interfaces/IRegisterMemberModel';
import { ICreateQRCode } from '@/Interfaces/ICreateQRCode';
import { useRouter } from 'vue-router';
import { createQRCodeDto} from '@/GlobalValue/GlobalValue';
import { useUserStore } from '@/store/UserStrore';

const router = useRouter()
const userStore = useUserStore()
const rechargePlans = ref<IRechargePlanDto[]>({} as IRechargePlanDto[])
const expirationTime = ref<Date>()
const store = ref<IStore>()
const userId = userStore.userId
const storeId = userStore.storeId


const onSelected = (rechargePlanId: number) => {
    rechargePlans.value.forEach(m => {
        m.isSelected = false
        if (m.id == rechargePlanId)
            m.isSelected = !m.isSelected
    });
}

const onCreat = async () => {
    rechargePlans.value.forEach(m => {
        if (m.isSelected){
            createQRCodeDto.value.money = m.chargeMoney
            createQRCodeDto.value.times = m.times
        }
    });
    if (userId != null)
    createQRCodeDto.value.userId = userId
    if (expirationTime.value != null)
    createQRCodeDto.value.expirationTime = expirationTime.value
    if (storeId != null)
    createQRCodeDto.value.storeId = storeId
    router.push('qrcode')
    // console.log(createQRCodeDto.value);
}

onMounted(async () => {
    let date = new Date()
    let year = date.getFullYear() + 1
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const todayStr = `${year}-${month}-${day}`;
    expirationTime.value = todayStr as unknown as Date
    store.value = await getStore() as unknown as IStore
    rechargePlans.value = await getRechargePlanRequest() as unknown as IRechargePlanDto[]
    console.log(store.value);
})
</script>

<style lang="scss" scoped>
.header-img-pad-container {
    display: flex;
    margin-top: 30px;
}

.header-img-pad {
    display: flex;
    flex-direction: column;
    height: 192px;
    width: 100%;
    margin: 0px 30px 0px 30px;
    background-image: url(../../../public/CardBg.jpg);
    align-items: center;
    justify-content: center;

    span {
        color: white;
        font-size: 25px;
        margin: 5px;
    }
}

.pay-pad-container{
    display: flex;
    flex-direction: column;
    span{
        margin: 5% 5% 0 5%;
    }
}

.card-input-list {
    display: flex;
    flex-wrap: wrap;
    flex-direction: row;
    flex: 1;
}

.card-input-item {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    margin: 5% 0% 5% 5%;
    height: 50px;
    width: 100px;
    border: 1px solid green;
    border-radius: 10px;

    span {
        margin: 0px;
    }

    span:nth-child(2) {
        font-size: 13px;
    }
}

.card-input-item-selected {
    background-color: green;
    color: white;
}

.card-time-pad{
    // display: flex;
    span{
        margin: 5%;
    }
    input{
        margin: 5% 5% 5% 0;
    }
}

.btn-pad{
    display: flex;
    align-items: center;
    justify-content: center;
    margin: 10% 0 10% 0;
    button{
        width: 80%;
        padding: 10px;
        border: none;
        border-radius: 20px;
        background-color: green;
        color: white;
        font-size: 15px;
    }
}
</style>