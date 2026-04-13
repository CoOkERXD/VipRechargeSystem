<template>
    <div class="search-pad">
        <div class="search-input">
            <span class="iconfont icon-sousuo"></span>
            <input placeholder="用户手机号、昵称" type="text" @input="onSearch" v-model="searchText" />
        </div>
    </div>
    <div class="member-list-container" v-if="members.length != 0">
        <div class="member-list-pad" v-for="member in members" :key="member.id">
            <div class="member-card">
                <img :src="member.imgUrl" alt="用户头像">
                <span>{{ member.name }}</span>
                <div class="member-card-btn">
                    <button @click="onPay(member.id)">充值</button>
                    <button @click="onDebit(member.id)">扣款</button>
                    <button @click="onMore(member.id)">更多</button>
                </div>
            </div>
            <hr>
        </div>
        <!-- <div class="member-list-pad">
            <div class="member-card">
                <img src="../../public/member.png" alt="用户头像">
                <span>张三</span>
                <div class="member-card-btn">
                    <button>充值</button>
                    <button>扣款</button>
                    <button>更多</button>
                </div>
            </div>
            <hr>
        </div> -->
    </div>
    <span v-else class="exist-pad">会员不存在</span>
</template>

<script setup lang="ts">
import { getMembers } from '@/HttpRequest/MemberRequest';
import { IMemberDto } from '@/Interfaces/IMemberDto';
import router from '@/router';
import { useIsChargeStore } from '@/store/IsChargeStore';
import { onMounted, ref } from 'vue';

const isChargeStore = useIsChargeStore()

const index = ref(1)
const members = ref<IMemberDto[]>([])
const searchText = ref('')
let timer: any = null

const getMember = async (searchText: string) => {
    const result = await getMembers({ page: index.value, take: 20, searchText: searchText }) as unknown as IMemberDto[]
    members.value = [...members.value, ...result]
    // result.forEach((member: Member) => {
    //     members.value?.push(member)
    // });
    // console.log(members.value);
}

const handleScroll = async () => {
    var htmlDom = document.querySelector("html");
    var htmlHeight = htmlDom!.offsetHeight;
    var scrollTop = htmlDom!.scrollTop;
    var screenHeight = document.documentElement.clientHeight;
    var diffHeight = htmlHeight - scrollTop - screenHeight;
    if (diffHeight <= 0 && scrollTop > 0) {
        await onPageChange(searchText.value);
    }
}

const onPageChange = async (searchText: string) => {
    index.value++
    await getMember(searchText);
    // console.log(index.value);
}

const onSearch = async () => {
    clearTimeout(timer)
    timer = setTimeout(async () => {
        members.value = []
        index.value = 1
        await getMember(searchText.value)
        console.log(members.value);
    }, 1000);
    // console.log(searchText);
}

const onPay = (memberId: number) => {
    isChargeStore.setIsCharge(true)
    router.push({
        path: '/card',
        query: { memberId }
    })
}

const onDebit = (memberId: number) => {
    isChargeStore.setIsCharge(false)
    router.push({
        path: '/card',
        query: { memberId }
    })
}

const onMore = (memberId: number) => {
    router.push({
        path: '/membercarddetail',
        query: { memberId }
    })
}

onMounted(async () => {
    window.addEventListener("scroll", handleScroll);
    members.value = await getMembers({ page: index.value, take: 20, searchText: searchText.value }) as unknown as IMemberDto[];
    // console.log(members.value);
})

</script>

<style lang="scss" scoped>
.search-pad {
    position: fixed;
    top: 0;
    display: flex;
    height: 50px;
    width: 100%;
    background-color: #ccc;
    justify-content: center;
    align-items: center;

    .search-input {
        background-color: white;
        border-radius: 10px;
        padding: 0px 10px 0px 10px;

        input {
            margin: 0px 0px 0px 5px;
            align-items: center;
            border: none;
            outline: none;
        }
    }
}

.member-list-container {
    margin-top: 60px;
    padding-bottom: 15%;
}

.member-list-pad {
    display: flex;
    flex-direction: column;
    margin: 10px;

    hr {
        width: 100%;
        height: 1px;
        border: none;
        background-color: #ccc;
    }
}

.member-card {
    display: flex;
    margin-bottom: 5px;

    span {
        margin-left: 10px;
    }

    img {
        border-radius: 50%;
        height: 26px;
        width: 26px;
    }
}

.member-card-btn {
    display: flex;
    margin-left: auto;

    button {
        border: none;
        border-radius: 5px;
        padding: 0px 10px 0px 10px;
        color: white;
        margin: 0px 10px 0px 10px;
    }

    button:nth-child(1) {
        background-color: green;
    }

    button:nth-child(2) {
        background-color: rgb(163, 161, 28);
    }

    button:nth-child(3) {
        background-color: rgb(167, 55, 89);
    }
}

.exist-pad {
    display: flex;
    justify-content: center;
    margin-top: 10px;
    color: #aaa;
    margin-top: 15%;
}
</style>