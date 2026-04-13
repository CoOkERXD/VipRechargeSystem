import { ICreateQRCode } from "@/Interfaces/ICreateQRCode";
import { ref } from "vue";

export var isChargeGlobal = ref<boolean>(false)

export var createQRCodeDto = ref<ICreateQRCode>({} as ICreateQRCode)

// export var GlobleUserId = ref<number>()

// export var GlobleStoreId = ref<number>()