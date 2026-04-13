<template>
    <div class="index-pad">
        <span>操作员</span>
        <span>今日收款{{ income?.times ?? 0 }}笔，合计</span>
        <span>￥<span>{{ income?.money ?? 0 }}</span></span>
    </div>
    <div class="footer-pad">
        <span>客服热线：{{ store?.contactPhone }}</span>
    </div>
</template>

<script setup lang="ts">
import { getTodayIncomeAsync } from '@/HttpRequest/IncomeRequest';
import { getStore } from '@/HttpRequest/StoreRequest';
import { IIncome } from '@/Interfaces/IIncome';
import { IStore } from '@/Interfaces/IStore';
import { getToday } from '@/Utility/GetToday';
import { onMounted, ref } from 'vue';

const income = ref<IIncome>()
const store = ref<IStore>()

onMounted(async () => {
    let today = getToday() as unknown as Date
    income.value = await getTodayIncomeAsync({ date: today }) as unknown as IIncome
    store.value = await getStore() as unknown as IStore
})
</script>

<style lang="scss" scoped>
.index-pad {
    display: flex;
    flex-direction: column;
    // justify-content: center;
    align-items: center;
    background-color: green;
    height: 200px;

    span {
        margin: 10px;
        color: white;
    }

    span:nth-child(3) {
        font-size: 20px;
    }

    span:nth-child(3) {
        span:nth-child(1) {
            font-size: 40px;
            font-weight: 10px;
        }
    }
}

.footer-pad {
    display: flex;
    justify-content: center;
    margin-top: 10px;
    color: #747474;
    font-size: 13px;
}
</style>