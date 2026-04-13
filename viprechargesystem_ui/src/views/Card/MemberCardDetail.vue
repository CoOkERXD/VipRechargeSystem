<template>
    <div v-if="member.card" class="page-container">
        <div class="member-container">
            <div class="member-pad">
                <div class="member-image-pad">
                    <img :src="member.imgUrl" alt="">
                </div>
                <div class="member-detail-pad">
                    <span>{{ member.name }}</span>
                    <span>昵称：{{ member.userName }}</span>
                </div>
            </div>
            <div @click="onToPersonal(memberId)" class="icon-pad">
                <span class="iconfont icon-youjiantou"></span>
            </div>
        </div>
        <div class="btn-container">
            <div class="btn-list">
                <div class="btn-pad-container">
                    <div @click="onCharge(memberId)" class="btn-pad">
                        <span class="iconfont icon-chongzhi"></span>
                        <span>充卡</span>
                    </div>
                </div>
                <div class="btn-pad-container">
                    <div class="btn-pad">
                        <span v-if="member?.card?.times != null">{{ member?.card?.times }}次</span>
                        <span v-else>{{ member?.card?.money }}元</span>
                        <span>余额</span>
                    </div>
                </div>
                <div class="btn-pad-container">
                    <div @click="onDebit(memberId)" class="btn-pad">
                        <span class="iconfont icon-koukuanguize"></span>
                        <span>扣卡</span>
                    </div>
                </div>
                <div class="btn-pad-container">
                    <div @click="onCheck(memberId)" class="btn-pad">
                        <span class="iconfont icon-zhangdan"></span>
                        <span>账单</span>
                    </div>
                </div>
                <div class="btn-pad-container">
                    <div @click="onOpen" class="btn-pad">
                        <label>{{ member.card.expirationTime }}</label>
                        <span>有效期</span>
                    </div>
                </div>
                <div class="btn-pad-container">
                    <div @click="onDelete(memberId)" class="btn-pad">
                        <span class="iconfont icon-tui"></span>
                        <span>退卡</span>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div v-else class="no-info">未找到卡信息</div>
    <div v-if="isOpen" class="update-date-container">
        <div v-if="updateModel" class="update-pad">
            请输入新的日期
            <input v-model="updateModel.date" type="date">
            <div class="btn-update-pad">
                <button @click="onConfirm">确认</button>
                <button @click="onConcel">取消</button>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { deleteCardInfo, updateCardDateInfo, updateCardInfo } from '@/HttpRequest/CardRequet';
import { getMemberById } from '@/HttpRequest/MemberRequest';
import { ICardUpdateDate } from '@/Interfaces/ICardUpdateDate';
import { IChargeModel } from '@/Interfaces/IChargeModel';
import { IMemberDtoForCardDetail } from '@/Interfaces/IMemberDtoForCardDetail';
import { useIsChargeStore } from '@/store/IsChargeStore';
import { useUserStore } from '@/store/UserStrore';
import { onMounted, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';

const route = useRoute()
const router = useRouter()
const isChargeStore = useIsChargeStore()
const userStore = useUserStore()

const member = ref<IMemberDtoForCardDetail>({} as IMemberDtoForCardDetail)
const memberId = +(route.query.memberId ?? 0)
const isOpen = ref<Boolean>(false)
const updateModel = ref<ICardUpdateDate>({} as ICardUpdateDate)

const onToPersonal = (memberId: number) => {
    router.push({
        path: 'member',
        query: { memberId }
    })
}

const onCharge = (memberId: number) => {
    isChargeStore.setIsCharge(true)
    router.push({
        path: 'card',
        query: { memberId }
    })
}

const onDebit = (memberId: number) => {
    isChargeStore.setIsCharge(false)
    router.push({
        path: 'card',
        query: { memberId }
    })
}

const onCheck = (memberId: number) => {
    router.push({
        path: 'cardwriteoff',
        query: { memberId }
    })
}

const onDelete = async (memberId: number) => {
    let isOK = await deleteCardInfo({ memberId: memberId, storeId: userStore.storeId as number })
    if (isOK) {
        alert('成功')
    }
    else {
        alert('失败')
    }
    router.push({
        path: 'vip',
    })
}

const onOpen = () => {
    isOpen.value = true
}
const onConfirm = async () => {
    updateModel.value.cardId = member.value.card.id
    const result = await updateCardDateInfo(updateModel.value)
    if (result){
        alert('成功')
        location.reload()
    }else{
        alert('失败')
    }
}

const onConcel = () => {
    isOpen.value = false
}

const onUpdateDate = async (date: Date) => {
    
}

onMounted(async () => {
    member.value = await getMemberById({ memberId }) as unknown as IMemberDtoForCardDetail
    if (updateModel.value)
    updateModel.value.date = member.value.card.expirationTime
    // console.log(member.value.card);
})
</script>

<style lang="scss" scoped>
.page-container {
    display: flex;
    flex-direction: column;
    margin-bottom: 10%;
}

.member-container {
    display: flex;
    width: 100%;
    border-bottom: 10px solid #eeeeff;

    span:nth-child(2) {
        margin-left: auto;
    }
}

.member-pad {
    display: flex;
    width: 100%;
}

.member-image-pad {
    display: flex;
    margin: 5%;

    img {
        border-radius: 50%;
        width: 56px;
        height: 56px;
    }
}

.member-detail-pad {
    display: flex;
    flex-direction: column;
    margin-top: 5%;

    span {
        font-size: 15px;
    }

}

.icon-pad {
    margin-right: 5%;
    display: flex;
    justify-content: center;
    align-items: center;
}

.btn-container {
    display: flex;
}

.btn-list {
    position: relative;
    display: flex;
    width: 100%;
    flex-wrap: wrap;
    justify-content: center;
    align-items: center;
}

.btn-pad-container {
    position: relative;
    display: flex;
    width: auto;
    flex: 1;
    flex-wrap: wrap;
    margin: 10%;
    // padding: 15%;
    justify-content: center;
    align-items: center;
    // border-right: 1px solid #eeeeee;
    // border-bottom: 1px solid #eeeeee;
    aspect-ratio: 1 / 1;

    span:nth-child(1) {
        white-space: nowrap;
        color: #167ccb;
        font-size: 20px;
    }

    span:nth-child(2) {
        margin-top: 10px;
    }
}

.btn-pad {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    aspect-ratio: 1 / 1;

    label {
        white-space: nowrap;
        font-size: 15px;
    }
}

.icon-chongzhi {
    color: #aaabbb !important;
    font-size: 28px !important;
}

.icon-koukuanguize {
    color: #aaabbb !important;
    font-size: 28px !important;
}

.icon-tui {
    color: #aaaaaa !important;
    font-size: 28px !important;
}

.icon-zhangdan {
    color: #aaabbb !important;
    font-size: 28px !important;
}

.no-info {
    display: flex;
    justify-content: center;
    align-items: center;
    color: #aaaabb;
    margin-top: 10%;
}

.update-date-container {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    background-color: rgba(0, 0, 0, 0.5);
    display: flex;
    justify-content: center;
    align-items: center;
    z-index: 100000;
}

.update-pad {
    display: flex;
    flex-direction: column;
    background: white;
    padding: 20%;
    width: 100%;
    border-radius: 8px;
    text-align: center;
    input{
        margin-top: 20%;
        border: none;
        background-color: #eeeeee;
        border-bottom: 2px solid green;
    }
}

.btn-update-pad{
    display: flex;
    justify-content: space-between;
    align-items: unset;
    flex: 1;
    width: 100%;
    margin-top: 30%;
    button {
        border: none;
        border-radius: 5px;
        padding: 0px 10px 0px 10px;
        color: white;
        margin: 0px 10px 0px 10px;
        background-color: green;
        font-size: 20px;
    }
}
</style>