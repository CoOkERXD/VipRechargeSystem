<template>
    <div class="container">
        <div class="image-pad">
            <img :src="member?.imgUrl" alt="">
        </div>
        <div v-if="member" class="detail-pad-container">
            <div class="detail-pad">
                <span>昵称：</span>
                <input v-model="member.userName" />
            </div>
            <hr>
        </div>
        <div v-if="member" class="detail-pad-container">
            <div class="detail-pad">
                <span>姓名：</span>
                <input v-model="member.name" />
            </div>
            <hr>
        </div>
        <div v-if="member" class="detail-pad-container">
            <div class="detail-pad">
                <span>手机号：</span>
                <input v-model="member.phone" />
            </div>
            <hr>
        </div>
        <div v-if="member" class="detail-pad-container">
            <div class="detail-pad">
                <span>性别：</span>
                <input v-model="member.gender" />
            </div>
            <hr>
        </div>
        <div @click="onSave(memberId)" class="btn-pad">
            <button>保存</button>
        </div>
    </div>
</template>

<script setup lang="ts">
import { getMemberById } from '@/HttpRequest/MemberRequest';
import { IMemberDto } from '@/Interfaces/IMemberDto';
import { onMounted, ref } from 'vue';
import { useRoute } from 'vue-router';

const route = useRoute()

const member = ref<IMemberDto>()
const memberId = +(route.query.memberId ?? 0)

const onSave = (memberId: number) => {
    console.log(member.value);
}

onMounted(async () => {
    member.value = await getMemberById({ memberId }) as unknown as IMemberDto
})
</script>

<style lang="scss" scoped>
.container {
    display: flex;
    flex-direction: column;
}

.image-pad {
    display: flex;
    justify-content: center;
    align-items: center;
    margin-top: 5%;
    margin-bottom: 5%;

    img {
        border-radius: 50%;
        height: 86px;
        width: 86px;
    }
}

.detail-pad-container {
    display: flex;
    flex-direction: column;

    hr {
        width: 100%;
        height: 1px;
        border: none;
        background-color: #ccc;
    }

    span {
        color: #aaaaaa;
    }

    input {
        border: none;
        outline: none;
        margin-left: 3%;
    }
}

.detail-pad {
    display: flex;
    margin: 10px;
}

.btn-pad {
    display: flex;
    justify-content: center;
    align-items: center;

    button {
        background-color: green;
        padding: 10px 50px 10px 50px;
        width: 80%;
        border-radius: 20px;
        margin-top: 30px;
        color: white;
        border: none;
    }
}
</style>