<template>
    <router-link to="/personal">
        <div class="me-container">
            <div class="me-item-main-pad">
                <img :src="user?.imgUrl" alt="用户头像">
                <div class="me-detail-container">
                    <div class="me-detail-pad">
                        <div class="me-detail">
                            <span>{{ user?.userName }}</span>
                            <span>账号：{{ user?.phone }}</span>
                        </div>
                    </div>
                    <span class="iconfont icon-youjiantou"></span>
                </div>
            </div>
        </div>
    </router-link>
    <div class="me-list">
        <router-link to="/store">
            <div class="me-item-pad-container">
                <div class="me-item-pad-message">
                    <span class="iconfont icon-wendang"></span>
                    <span>店铺基本信息</span>
                    <span class="iconfont icon-youjiantou"></span>
                </div>
                <div class="me-item-hr">
                    <hr>
                </div>
            </div>
        </router-link>
        <router-link to="/Setting">
            <div class="me-item-pad-container">
                <div class="me-item-pad-setting">
                    <span class="iconfont icon-wo"></span>
                    <span>系统设置</span>
                    <span class="iconfont icon-youjiantou"></span>
                </div>
                <div class="me-item-hr">
                    <hr>
                </div>
            </div>
        </router-link>
        <div class="me-item-pad-container" @click="onLogout">
            <div class="me-item-pad-logout">
                <span class="iconfont icon-logout"></span>
                <span>退出</span>
                <span class="iconfont icon-youjiantou"></span>
            </div>
            <div class="me-item-hr">
                <hr>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { getUser } from '@/HttpRequest/UserRequest';
import { IStore } from '@/Interfaces/IStore';
import { IUserForMe } from '@/Interfaces/IUserForMe';
import { IUserInfo } from '@/Interfaces/IUserInfo';
import { useUserStore } from '@/store/UserStrore';
import { onMounted, ref } from 'vue';
import { useRouter } from 'vue-router';

const router = useRouter()
const userStore = useUserStore()

const user = ref<IUserForMe>()

const onLogout = () => {
    localStorage.clear();
    router.push('/login');
}

onMounted(async () => {
    let userId = userStore.userId ?? 0
    user.value = await getUser({ userId }) as unknown as IUserForMe
})
</script>

<style lang="scss" scoped>
.me-container {
    display: flex;
    flex-direction: row;
    width: 100%;
    border-bottom: 10px solid #eeeeff;
}

.me-item-main-pad {
    display: flex;
    margin: 10px;
    width: 100%;


    img {
        border-radius: 50%;
        height: 46px;
        width: 46px;
    }
}

.me-detail-container {
    display: flex;
    margin-left: 10px;
    width: 100%;

    span {
        display: flex;
        margin-left: auto;
        align-items: center;
    }
}

.me-detail-pad {
    display: flex;
    flex-direction: row;
}

.me-detail {
    display: flex;
    flex-direction: column;

    span {
        margin: 1px;
    }

    span:nth-child(1) {
        font-size: 17px;
    }

    span:nth-child(2) {
        font-size: 11px;
        color: #777777;
    }
}

.me-list {
    margin-top: 20px;
    display: flex;
    flex-direction: column;
}

.me-item-pad-container {
    width: 100%;
    display: flex;
    flex-direction: column;
}

* {
    a {
        display: flex;
        justify-content: center;
        align-items: center;
        text-decoration: none;
        color: black;
    }
}

.me-item-pad-container {
    display: flex;
    flex-direction: column;
}

.me-item-hr {
    display: flex;

    hr {
        border: none;
        height: 1px;
        background-color: #ccc;
        width: 100%;
    }
}

.me-item-pad-message {
    display: flex;
    justify-content: center;
    align-items: center;

    span {
        margin: 10px;
    }

    span:nth-child(1) {
        padding: 10px;
        border-radius: 20px;
        background-color: rgb(199, 18, 199);
        color: white !important;
    }

    span:nth-child(3) {
        margin-left: auto;
    }
}

.me-item-pad-setting {
    display: flex;
    justify-content: center;
    align-items: center;

    span {
        margin: 10px;
    }

    span:nth-child(1) {
        padding: 10px;
        border-radius: 20px;
        background-color: rgb(243, 181, 9);
        color: white !important;
    }

    span:nth-child(3) {
        margin-left: auto;
    }
}

.me-item-pad-logout {

    display: flex;
    justify-content: center;
    align-items: center;

    span {
        margin: 10px;
    }

    span:nth-child(1) {
        padding: 10px;
        border-radius: 20px;
        background-color: rgb(24, 216, 250);
        color: white !important;
    }

    span:nth-child(3) {
        margin-left: auto;
    }
}
</style>