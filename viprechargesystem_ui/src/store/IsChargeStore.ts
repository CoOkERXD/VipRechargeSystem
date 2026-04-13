import { defineStore } from "pinia";
import { ref } from "vue";

export const useIsChargeStore = defineStore('isCharge', () => {
    const isCharge = ref<boolean>(false)

    function setIsCharge (value: boolean) {
        isCharge.value = value
    }
    
    return { isCharge, setIsCharge }
},
{
    persist: true
})