<template>
    <div class="container">
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>店铺名称：{{ store?.name }}</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>所在城市：{{ store?.city }}</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>门店地址：{{ store?.address }}</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>联系人：{{ store?.contactName }}</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>联系电话：{{ store?.contactPhone }}</span>
                <span></span>
            </div>
            <hr>
        </div>
    </div>
</template>

<script setup lang="ts">
import { getStore } from '@/HttpRequest/StoreRequest';
import { IStore } from '@/Interfaces/IStore';
import { useUserStore } from '@/store/UserStrore';
import { onMounted, ref } from 'vue';

const store = ref<IStore>()

onMounted(async () => {
    store.value = await getStore() as unknown as IStore
})
</script>

<style lang="scss" scoped>
.container {
    display: flex;
    flex-direction: column;
}

.detail-pad-container {
    display: flex;
    flex-direction: column;
    margin: 10px;

    hr {
        height: 1px;
        width: 100%;
        border: none;
        background-color: #ccc;
    }

    input {
        border: none;
        outline: none;
    }
}

.detail-pad {
    display: flex;
    align-items: center;

    span:nth-child(1) {
        color: #777;
    }
    span:nth-child(2) {
        flex: 1;
        text-align: center;
    }
}
</style>