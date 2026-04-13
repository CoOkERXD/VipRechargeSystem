<template>
    <div class="container">
        <div class="image-pad">
            <img src="../../../public/member.png" alt="">
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>姓名：</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>手机号：</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>店铺名称：</span>
                <span></span>
            </div>
            <hr>
        </div>
        <div class="detail-pad-container">
            <div class="detail-pad">
                <span>员工</span>
                <span></span>
            </div>
            <hr>
        </div>
    </div>
</template>

<script setup>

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
    margin: 10px 0px 30px 0px;
    img {
        height: 66px;
        width: 66px;
    }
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