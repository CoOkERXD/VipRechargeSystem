<template>
    <div class="card-img-pad">
        <div class="img-pad">
            <div class="head-pad">
                <span>{{ cardInfo.memberName }}</span>
                <span>No. {{ cardInfo.no }}</span>
            </div>
            <div class="mid-pad">
                <span>余</span>
                <span v-if="cardInfo.times != null">{{ cardInfo.times }}次</span>
                <span v-else>{{ cardInfo.money }}元</span>
            </div>
            <div class="footer-pad">
                <span>{{ cardInfo.storeName }}</span>
                <span>有效期至 {{ cardInfo.expirationTime }}</span>
            </div>
        </div>
    </div>
    <div v-if="isChargeStore.isCharge" class="card-input-pad-container">
        <div class="card-input-pad">
            <span>选择充值</span>
            <div class="card-input-list">
                <div :class="{
                    'card-input-item': true,
                    'card-input-item-selected': rechargePlan.isSelected
                }" v-for="rechargePlan in rechargePlans" :key="rechargePlan.id" @click="onSelected(rechargePlan.id)">
                    <span v-if="rechargePlan.chargeMoney != null">充{{ rechargePlan.chargeMoney }}元</span>
                    <span v-if="rechargePlan.times != null">{{ rechargePlan.times }}次</span>
                </div>
                <!-- <div :class="{'card-input-item': true,
                          'card-input-item-selected': isSelected == 2}">
                <span>充300元</span>
                <span>5次</span>
            </div> -->
            </div>
            <div class="card-time-pad">
                <span>截止时间</span>
                <input v-model="chargeModel.expirationTime" type="date">
            </div>
            <div class="card-footer-pad">
                <button @click="onCharge(chargeModel)">立即充值</button>
            </div>
        </div>
    </div>
    <div v-else class="debit-pad">
        <span>本次消费</span>
        <div class="input-pad">
            <input v-model="debitNum" type="text" placeholder="请在此输入">
        </div>
        <div class="btn-pad">
            <button @click="onDebit(chargeModel)">确认扣款</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { getCardInfo, updateCardInfo } from '@/HttpRequest/CardRequet';
import { getRechargePlanRequest } from '@/HttpRequest/RechargePlanRequest';
import { ICardInfo } from '@/Interfaces/ICardInfo';
import { IChargeModel } from '@/Interfaces/IChargeModel';
import { IRechargePlanDto } from '@/Interfaces/IRechargePlanDto';
import { useIsChargeStore } from '@/store/IsChargeStore';
import { useUserStore } from '@/store/UserStrore';
import { onMounted, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';

const route = useRoute()
const router = useRouter()
const userStore = useUserStore()
const isChargeStore = useIsChargeStore()
const userId = userStore.userId
const cardInfo = ref<ICardInfo>({} as ICardInfo)
const rechargePlans = ref<IRechargePlanDto[]>({} as IRechargePlanDto[])
const debitNum = ref<number>();
// const sumbmitDate = ref<Date>();
const chargeModel = ref<IChargeModel>({} as IChargeModel)

const updateCard = async (isCharge: boolean, chargeModel: IChargeModel) => {
    chargeModel.cardId = cardInfo.value.id;
    chargeModel.isRecharge = isCharge;
    if (isCharge) {
        rechargePlans.value.forEach(m => {
            if (m.isSelected && userId != null) {
                chargeModel.money = m.chargeMoney;
                if (m.times != null) {
                    chargeModel.times = m.times;
                }
                chargeModel.userId = userId
            }
            // if (chargeModel.expirationTime == null) {
            //     chargeModel.expirationTime = cardInfo.value.expirationTime
            // }
        });
    }
    else {
        chargeModel.expirationTime = cardInfo.value.expirationTime
    }

    if (debitNum.value != undefined && isCharge == false) {
        console.log(cardInfo.value);
        chargeModel.money = debitNum.value;
        if (cardInfo.value.times != null) {
            chargeModel.money = null;
            chargeModel.times = debitNum.value;
        }
    }
    console.log(chargeModel);

    // console.log(userId.value);
    if (chargeModel.times == undefined && chargeModel.money == undefined) {
        // console.log(chargeModel.times);
        return null;
    }
    if (new Date(cardInfo.value.expirationTime).getTime() < new Date().getTime() && isChargeStore.isCharge == false) {
        alert('卡已过期')
        return null
    }
    if (debitNum.value) {
        if (isNaN(debitNum.value) || debitNum.value <= 0) {
            alert('请输入正确的数字')
            return null
        }
        if ((cardInfo.value.times < debitNum.value && cardInfo.value.times != null || cardInfo.value.money < debitNum.value && cardInfo.value.money != null) && isChargeStore.isCharge == false) {
            alert('余额不足')
            return null
        }
    }
    // if (isChargeGlobal.value == true) {
    //     // return null
    //     return await updateCardInfo(chargeModel)
    // }
    // console.log(chargeModel);
    return await updateCardInfo(chargeModel)
}

const onCharge = async (chargeModel: IChargeModel) => {
    isChargeStore.setIsCharge(true)
    var result = await updateCard(isChargeStore.isCharge, chargeModel)
    if (result != null) {
        router.push('/chargesuccess')
    }
    else {
        alert('出错啦！');
    }
}

const onDebit = async (chargeModel: IChargeModel) => {
    isChargeStore.setIsCharge(false)
    var result = await updateCard(isChargeStore.isCharge, chargeModel)
    // console.log(chargeModel);
    if (result != null) {
        router.push('/chargesuccess')
    }
    else {
        alert('出错啦！');
    }
}

const onSelected = (rechargePlanId: number) => {
    rechargePlans.value.forEach(m => {
        m.isSelected = false
        if (m.id == rechargePlanId)
            m.isSelected = !m.isSelected
    });
}

onMounted(async () => {
    if (route.query.memberId != null) {
        const memberId: number = +route.query.memberId
        cardInfo.value = await getCardInfo({ memberId: memberId }) as unknown as ICardInfo
        rechargePlans.value = await getRechargePlanRequest() as unknown as IRechargePlanDto[]
        // console.log(chargeModel.value);
    }

    if (isChargeStore.isCharge == true) {
        let date = new Date()
        let year = date.getFullYear() + 1
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        const todayStr = `${year}-${month}-${day}`;
        chargeModel.value.expirationTime = todayStr as unknown as Date
        debitNum.value = 1;
    }
})
</script>

<style lang="scss" scoped>
.card-img-pad {
    display: flex;
    justify-content: center;
    align-items: center;
    margin-top: 30px;
}

.img-pad {
    display: flex;
    flex-direction: column;
    height: 192px;
    width: 100%;
    margin: 0px 30px 0px 30px;
    background-image: url(../../../public/CardBg.jpg);

    span {
        color: white;
        margin: 5px;
    }
}

.head-pad {
    display: flex;
    justify-content: space-between;
    height: 30%;
}

.mid-pad {
    display: flex;
    justify-content: center;
    align-items: center;
    height: 30%;

    span {
        color: white;
        margin: 0px;
    }

    span:nth-child(2) {
        font-size: 30px;
        margin-bottom: 10px;
    }
}

.footer-pad {
    display: flex;
    justify-content: space-between;
    margin-top: auto;

    span:nth-child(1) {
        margin: 10px;
        font-size: 13px;
    }

    span:nth-child(2) {
        margin: 10px;
        font-size: 10px;
        margin-top: auto;
    }
}

.card-input-pad {
    display: flex;
    flex-direction: column;
    margin-top: 50px;

    span {
        margin: 10px;
    }
}

.card-input-list {
    display: flex;
    flex-direction: row;
    flex-wrap: wrap;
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

.card-time-pad {
    input {
        border-style: solid;
        text-align: center;
        outline: none;
    }
}

.card-footer-pad {
    display: flex;
    justify-content: center;
    align-items: center;
    margin-top: 50px;
    margin-bottom: 30%;

    button {
        width: 80%;
        padding: 10px;
        border: none;
        border-radius: 20px;
        background-color: green;
        color: white;
        font-size: 15px;
    }
}

.debit-pad {
    display: flex;
    flex-direction: column;

    span {
        margin: 30px 0px 0px 20px
    }
}

.input-pad {
    display: flex;
    justify-content: center;
    align-items: center;

    input {
        border: 2px solid green;
        border-radius: 5px;
        outline: none;
        font-size: 15px;
        padding: 8px;
        width: 70%;
        margin-top: 20px;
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
        margin-top: 80px;
    }
}
</style>