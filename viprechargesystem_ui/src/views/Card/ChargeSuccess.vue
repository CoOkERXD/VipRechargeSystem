<template>
    <div class="container">
        <span class="iconfont icon-duihao2"></span>
        <span v-if="isChargeGlobal">充值成功</span>
        <span v-else>核销成功</span>
    </div>
</template>

<script setup>
import { isChargeGlobal } from '@/GlobalValue/GlobalValue';
</script>

<style lang="scss" scoped>
.container {
    height: 800px;
    display: flex;
    justify-content: center;
    align-items: center;

    span {
        font-size: 30px;
    }

    span:nth-child(1) {
        color: green;
    }
}
</style>