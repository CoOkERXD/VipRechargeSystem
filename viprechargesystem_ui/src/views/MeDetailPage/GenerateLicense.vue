<template>
    <div class="generate-container">
        此邀请码只能使用一次且24小时内有效
        <span>{{ code }}</span>
        <div class="btn-pad">
            <button @click="onGenerate">生成</button>
            <button @click="onCopy">复制</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { generateLicense } from '@/HttpRequest/LicenseCode';
import { ref } from 'vue';
import { useClipboard } from '@vueuse/core';

const { copy } = useClipboard()

const code = ref('')

const onGenerate = async () => {
    code.value = await generateLicense() as unknown as string
}

const onCopy = async () => {
    try {
        await copy(code.value)
        alert('复制成功')
    }
    catch {
        alert('复制失败，可能您的设备不兼容')
    }
}
</script>

<style lang="scss" scoped>
.generate-container {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    margin-top: 5%;

    span {
        overflow-wrap: break-word;
        width: 80%;
    }
}

.btn-pad {
    display: flex;
    width: 80%;
    justify-content: space-around;

    button {
        margin-top: 15%;
        border: none;
        border-radius: 25px;
        padding: 2%;
        width: 20%;
        font-size: 15px;
        color: white;
        background-color: green;
    }
}
</style>