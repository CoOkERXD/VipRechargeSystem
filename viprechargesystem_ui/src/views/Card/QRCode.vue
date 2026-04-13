<template>
    <div class="container">
        <span>请扫描二维码：</span>
        <img :src="qrcode" alt="">
    </div>
</template>

<script setup lang="ts">
import { createQRCodeDto } from '@/GlobalValue/GlobalValue';
import { getQRCode } from '@/HttpRequest/QRCodeAxios';
import { ICreateQRCode } from '@/Interfaces/ICreateQRCode';
import { onMounted, ref, watch } from 'vue';
import { useRoute } from 'vue-router';

const route = useRoute()
const qrcode = ref('')

watch(
    () => qrcode.value,
    (newValue, oldValue) => {
        // console.log(`newValue:${newValue}`);
        // console.log(`oldValue:${oldValue}`);
        if (newValue != oldValue){
            createQRCodeDto.value = {} as ICreateQRCode
            // console.log(createQRCodeDto.value);
        }
    }
)

onMounted(async () => {
    // console.log(qrcode);
    // console.log(createQRCodeDto.value);
    qrcode.value = await getQRCode(createQRCodeDto.value) as unknown as string
})
</script>

<style lang="scss" scoped>
.container{
    display: flex;
    flex-direction: column;
    span{
        margin: 10px;
        font-size: 20px;
    }
}
</style>