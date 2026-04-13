<template>
    <div class="container">
        <div @click="onChangePwd" class="main-pad">
            <span>修改密码</span>
            <span class="iconfont icon-youjiantou"></span>
        </div>
        <div v-if="role?.name == 'Boss'" @click="onAddPage" class="main-pad">
            <span>设置充值计划</span>
            <span class="iconfont icon-youjiantou"></span>
        </div>
        <div v-if="role?.name == 'Boss'" @click="onGenerate" class="main-pad">
            <span>生成邀请码</span>
            <span class="iconfont icon-youjiantou"></span>
        </div>
    </div>
</template>

<script setup lang="ts">
import { getRoleByRoleId } from '@/HttpRequest/RoleRequest';
import { IRole } from '@/Interfaces/IRole';
import { useUserStore } from '@/store/UserStrore';
import { onMounted, ref } from 'vue';
import { useRouter } from 'vue-router';

const userStore = useUserStore()
const router = useRouter()

const role = ref<IRole>()
const roleId = userStore.roleId ?? 0

const onChangePwd = () => {
    alert('模块开发中，请联系管理员')
    // router.push({
    //     path: 'changepwd',
    // })
}

const onAddPage = () => {
    router.push({
        path: 'plan',
        query: { storeId: userStore.storeId }
    })
}

const onGenerate = () => {
    router.push({
        path: 'generatecode',
    })
}

onMounted(async () => {
    role.value = await getRoleByRoleId({ roleId: roleId }) as unknown as IRole
})
</script>

<style lang="scss" scoped>
.container {
    display: flex;
    flex-direction: column;
    min-height: 100vh; 
    background-color: #eee !important;
}

.main-pad {
    display: flex;
    margin-top: 25px;
    background-color: white;
    padding: 5px;
    justify-content: center;
    align-items: center;

    span:nth-child(2) {
        margin-left: auto;
    }
}
</style>