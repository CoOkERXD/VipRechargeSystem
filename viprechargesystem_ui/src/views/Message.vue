<template>
    <div class="member-spend-container">
        <div class="member-spend-list" v-if="writeOffs.length > 0">
            <div v-for="writeOff in writeOffs" :key="writeOff.id" class="member-spend-card-container">
                <div class="member-spend-card">
                    <img :src="writeOff.imgUrl">
                    <div class="member-message-container">
                        <div class="member-message">
                            <div class="name-time-pad">
                                <span>{{ writeOff.memberName }}</span>
                                <span>{{ DateConvert(writeOff.date) }}</span>
                            </div>
                            <div class="detail-pad">
                                <span v-if="writeOff.times != null && !writeOff.isRecharge">核销{{ writeOff.times
                                    }}次</span>
                                <span
                                    v-else-if="writeOff.times != null && writeOff.money != null && writeOff.isRecharge">充值{{
                                    writeOff.money }}元，{{ writeOff.times }}次</span>
                                <span v-else-if="writeOff.times != null && writeOff.isRecharge">充值{{ writeOff.times
                                    }}次</span>
                                <span v-else-if="writeOff.money != null && !writeOff.isRecharge">核销{{ writeOff.money
                                    }}元</span>
                                <span v-else-if="writeOff.money != null && writeOff.isRecharge">充值{{ writeOff.money
                                    }}元</span>
                            </div>
                        </div>
                        <hr>
                    </div>
                </div>
            </div>

            <!-- <div class="member-spend-card-container">
                <div class="member-spend-card">
                    <img src="../../public/member.png" alt="">
                    <div class="member-message-container">
                        <div class="member-message">
                            <div class="name-time-pad">
                                <span>会员昵称</span>
                                <span>2026-03-15 16:15:01</span>
                            </div>
                            <div class="detail-pad">
                                <span>核销1次</span>
                            </div>
                        </div>
                        <hr>
                    </div>
                </div>
            </div> -->
        </div>
        <span class="no-content" v-else>无核销记录</span>
    </div>
</template>

<script setup lang="ts">
import { getWriteOffDto } from '@/HttpRequest/WriteOffRequest';
import { IWriteOffDto } from '@/Interfaces/IWriteOffDto';
import { DateConvert } from '@/Utility/DateComvert';
import { onMounted, ref } from 'vue';

const writeOffs = ref<IWriteOffDto[]>([])
const index = ref(1)

const GetWriteOffs = async () => {
    let dtos = await getWriteOffDto({page: index.value, take: 20 }) as unknown as IWriteOffDto[]
    writeOffs.value = [...writeOffs.value, ...dtos]
}

const handleScroll = async () => {
    var htmlDom = document.querySelector("html");
    var htmlHeight = htmlDom!.offsetHeight;
    var scrollTop = htmlDom!.scrollTop;
    var screenHeight = document.documentElement.clientHeight;
    var diffHeight = htmlHeight - scrollTop - screenHeight;
    // console.log(htmlDom);
    if (diffHeight <= 0 && scrollTop > 0) {
        await onPageChange();
    }
}

const onPageChange = async () => {
    index.value++
    await GetWriteOffs();
    // console.log(index.value);
}
onMounted(async () => {
    window.addEventListener("scroll", handleScroll);
    writeOffs.value = await getWriteOffDto({page: index.value, take: 20}) as unknown as IWriteOffDto[]
    // console.log(writeOffs.value);
})
</script>

<style lang="scss" scoped>
.member-spend-container {
    display: flex;
    flex-direction: row;
    margin-bottom: 60px;
    // justify-content: center;
    // align-items: center;
}

.member-spend-list {
    display: flex;
    flex-direction: column;
    width: 100%;
}

.member-spend-card {
    margin: 10px;

    img {
        border-radius: 50%;
        height: 46px;
        width: 46px;
    }

    display: flex;
    flex-direction: row;
    flex: 1;
}

.member-message-container {
    display: flex;
    flex-direction: column;
    width: 100%;

    hr {
        height: 1px;
        border: none;
        width: 100%;
        background-color: #ccc;
    }
}

.member-message {
    display: flex;
    flex-direction: column;
    margin-left: 10px;
}

.name-time-pad {
    display: flex;

    span:nth-child(2) {
        font-size: 11px;
        margin-left: auto;
    }
}

.detail-pad {
    display: flex;
    font-size: 13px;
    color: #aaaaaa;
}

.no-content{
    display: flex;
    width: 100%;
    color: #aaaabb;
    justify-content: center;
    align-items: center;
    margin-top: 5%;
}
</style>