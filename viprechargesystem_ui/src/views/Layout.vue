<template>
    <router-view />
    <div class="footer">
        <div class="btn-card">
            <!-- <div :class="style"> -->
            <div @click="onSelected(0)" :class="{
                'btn-card-container': true,
                'selectedMenuItem': isSelected == 0
            }">
                <span class="iconfont icon-shouye"></span>
                <span>首页</span>
            </div>
        </div>
        <div class="btn-card">
            <div @click="onSelected(1)" :class="{
                'btn-card-container': true,
                'selectedMenuItem': isSelected == 1
            }">
                <span class="iconfont icon-huiyuan"></span>
                <span>会员</span>
            </div>
        </div>
        <div @click="onApply()" class="btn-card-apply">
            <div class="btn-card-apply-item">
                <span class="iconfont icon-saomiao"></span>
                <span>办卡</span>
            </div>
        </div>
        <div class="btn-card">
            <div @click="onSelected(2)" :class="{
                'btn-card-container': true,
                'selectedMenuItem': isSelected == 2
            }">
                <span class="iconfont icon-xiaoxi"></span>
                <span>消息</span>
            </div>
        </div>
        <div class="btn-card">
            <div @click="onSelected(3)" :class="{
                'btn-card-container': true,
                'selectedMenuItem': isSelected == 3
            }">
                <span class="iconfont icon-wo"></span>
                <span>我</span>
            </div>
        </div>
    </div>
</template>
<script setup lang="ts">
import { convert, convertReverse } from '@/Utility/PathConvert';
import { onMounted, ref } from 'vue';
import { useRoute, useRouter } from 'vue-router';
// 其实这里可以采用把菜单引入数据库处理来实现高拓展性
const isSelected = ref(0)
const router = useRouter()
const route = useRoute()

const onSelected = (Selected: number) => {
    if (isSelected.value === Selected) return;
    isSelected.value = Selected;
    const path = convert(Selected);
    if (path) {
        router.push(path);
    }
    // console.log(path);
}

const onApply = () => {
    router.push('/addcard')
}

onMounted(async () => {
    const path = convertReverse(route.path)
    if (path) {
        isSelected.value = path
    }
    // console.log(path);
    // console.log(isSelected.value);
})
</script>

<style lang="scss" scoped>
.footer {
    background-color: white;
    display: flex;
    position: fixed;
    width: 100%;
    bottom: 0;
    z-index: 1000;
    border-top: 1px solid #ccc;
}

.btn-card-container {
    display: flex;
    flex-direction: column;
    justify-content: center;
    align-items: center;
    margin-top: 10px;
}

.btn-card {
    flex: 1;
    display: flex;
    flex-direction: column;
}

.btn-card-apply {
    display: flex;
}

.btn-card-apply-item {
    justify-content: center;
    align-items: center;
    flex: 1;
    margin-bottom: 20px;
    display: flex;
    flex-direction: column;
    padding: 5px 13px 5px 13px;
    background-color: green;
    border-radius: 30px;

    span {
        font-size: 13px;
        color: white !important;
    }

    span:nth-child(1) {
        font-size: 25px;
    }
}

.selectedMenuItem {
    span {
        color: green !important;
    }
}
</style>