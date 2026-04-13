<template>
    <div v-if="cardInfo" class="check-container">
        <div class="search-pad">
            <input v-model="cardInfo.createTime" type="date">
            <span>到</span>
            <input v-model="cardInfo.expirationTime" type="date">
            <button @click="onQueryByDate(cardInfo.createTime, cardInfo.expirationTime)">查询</button>
        </div>
        <div class="header-pad-container">
            <div class="header-pad">
                <span>{{ writeoffInfo?.sumMoney }}</span>
                <span>实收</span>
            </div>
            <div class="header-pad">
                <span>{{ writeoffInfo?.chargeCount }}</span>
                <span>充卡</span>
            </div>
            <div class="header-pad">
                <span>{{ writeoffInfo?.debitCount }}</span>
                <span>消费</span>
            </div>
        </div>
    </div>
    <div v-if="writeoffInfo" class="checkList">
        <div v-for="writeoff in writeoffInfo.writeOffDtos" class="check-pad">
            <div class="check-left-pad">
                <span>{{ DateConvert(writeoff.date) }}</span>
                <span>{{ store?.name }}</span>
            </div>
            <div class="check-right-pad">
                <div :class="{
                    'writeoff-pad-debit': !writeoff.isRecharge,
                    'writeoff-pad': writeoff.isRecharge
                }">
                    <span v-if="writeoff.isRecharge">+</span>
                    <span v-else>-</span>
                    <span v-if="writeoff.times">{{ writeoff.times }}次</span>
                    <span v-else>{{ writeoff.money }}元</span>
                </div>
                <span>{{ user?.userName }}</span>
                <span>{{ user?.roleName }}</span>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { getCardInfo } from '@/HttpRequest/CardRequet';
import { getMemberById } from '@/HttpRequest/MemberRequest';
import { getStore } from '@/HttpRequest/StoreRequest';
import { getUserRole } from '@/HttpRequest/UserRequest';
import { getCardWriteOffDto, getWriteOffDto } from '@/HttpRequest/WriteOffRequest';
import { ICardInfo } from '@/Interfaces/ICardInfo';
import { ICardWriteOffDto } from '@/Interfaces/ICardWriteOffDto';
import { IMemberDto } from '@/Interfaces/IMemberDto';
import { IStore } from '@/Interfaces/IStore';
import { IUserInfo } from '@/Interfaces/IUserInfo';
import { IWriteOffDto } from '@/Interfaces/IWriteOffDto';
import { useIsChargeStore } from '@/store/IsChargeStore';
import { useUserStore } from '@/store/UserStrore';
import { DateConvert } from '@/Utility/DateComvert';
import { onMounted, ref } from 'vue';
import { useRoute } from 'vue-router';


const route = useRoute()
const userStore = useUserStore()

const memberId = +(route.query.memberId ?? 0)
const cardInfo = ref<ICardInfo>()
const writeoffInfo = ref<ICardWriteOffDto>()
const store = ref<IStore>()
const user = ref<IUserInfo>()
const newStartTime = ref<Date>()
const newEndTime = ref<Date>()
const userId = userStore.userId
const index = ref<number>(1)
let timer: any = null

const getCardWriteOff = async () => {
    let dto = await getCardWriteOffDto({ memberId: memberId, startTime: cardInfo.value?.createTime, endTime: cardInfo.value?.expirationTime, page: index.value, take: 20 }) as unknown as ICardWriteOffDto
    if (writeoffInfo.value) {
        writeoffInfo.value.writeOffDtos = [
            ...(writeoffInfo.value?.writeOffDtos ?? []),
            ...dto.writeOffDtos
        ]
    }
    console.log(index.value);
    console.log(dto.writeOffDtos);
}

const onQueryByDate = (startTime: Date, endTime: Date) => {
    newStartTime.value = startTime
    newEndTime.value = endTime
    clearTimeout(timer)
    timer = setTimeout(async () => {
        if (writeoffInfo.value)
        writeoffInfo.value.writeOffDtos = [] as IWriteOffDto[]
        index.value = 1
        await getCardWriteOff()
    }, 1000);
}

const onPageChange = async () => {
    index.value++
    await getCardWriteOff();
    // console.log(index.value);
}

const handleScroll = async () => {
    var htmlDom = document.querySelector("html");
    var htmlHeight = htmlDom!.offsetHeight;
    var scrollTop = htmlDom!.scrollTop;
    var screenHeight = document.documentElement.clientHeight;
    var diffHeight = htmlHeight - scrollTop - screenHeight;
    if (diffHeight <= 0 && scrollTop > 0) {
        await onPageChange();
    }
}

onMounted(async () => {
    writeoffInfo.value = {} as ICardWriteOffDto
    window.addEventListener("scroll", handleScroll);
    cardInfo.value = await getCardInfo({ memberId }) as unknown as ICardInfo
    writeoffInfo.value = await getCardWriteOffDto({ memberId: memberId, page: index.value, startTime: cardInfo.value.createTime, endTime: cardInfo.value.expirationTime, take: 20 }) as unknown as ICardWriteOffDto
    store.value = await getStore() as unknown as IStore
    user.value = await getUserRole({ userId: userId }) as unknown as IUserInfo
})
</script>

<style lang="scss" scoped>
.check-container {
    position: fixed;
    display: flex;
    width: 100%;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    top: 0;
    border-bottom: 10px solid #eeeeff;
    background-color: white;
}

.search-pad {
    display: flex;
    margin-top: 2%;

    input {
        border: none;
        background-color: #eeeeee;
        border-bottom: 2px solid green;
    }

    span {
        margin: 0px 10px 0px 10px;
    }

    button {
        margin-left: 20px;
        border: none;
        border-bottom: 2px solid green;
    }

    button:hover{
        // color: white;
        background-color: greenyellow;
    }
}

.header-pad-container {
    display: flex;
    width: 100%;
    margin-top: 5%;
    justify-content: center;
    align-items: center;
}

.header-pad {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    flex: 1;
    margin-bottom: 5%;

    span:nth-child(1) {
        font-weight: 500;
        color: green;
        font-size: 20px;
    }

    span:nth-child(2) {
        color: #aaabbb;
        font-size: 15px;
    }
}

.checkList {
    display: flex;
    flex-direction: column;
    font-size: 15px;
    margin-top: 32%;
    margin-bottom: 15%;
}

.check-pad {
    display: flex;
    justify-content: space-between;
    border-bottom: 10px solid #eeeeff;
}

.check-left-pad {
    display: flex;
    flex-direction: column;
    margin: 2% 0% 2% 5%;

    span:nth-child(2) {
        color: #aaabbb;
    }
}

.check-right-pad {
    display: flex;
    flex-direction: column;
    justify-content: flex-end;
    margin: 2% 5% 2% 0%;

    span {
        text-align: end;
    }
}

.check-right {
    display: flex;
    flex-direction: column;
    justify-content: flex-end;
    margin: 2% 5% 2% 0%;

    span {
        text-align: end;
    }
}

.writeoff-pad {
    display: flex;
    justify-content: flex-end;

    span {
        color: green;
    }

}

.writeoff-pad-debit {
    display: flex;
    justify-content: flex-end;

    span {
        color: red;
    }

}
</style>