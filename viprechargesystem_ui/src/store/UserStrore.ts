import { defineStore } from "pinia";
import { ref } from "vue";

export const useUserStore = defineStore('user', () => {
    const userId = ref<number | null>()
    const storeId = ref<number | null>()
    const roleId = ref<number | null>()

    function setUserId (id: number) {
        userId.value = id
    }

    function setStoreId (id: number) {
        storeId.value = id
    }

    function setRoleId (id: number) {
        roleId.value = id
    }
    return { userId, storeId, roleId, setUserId, setStoreId, setRoleId }
}, {
    persist: true
})