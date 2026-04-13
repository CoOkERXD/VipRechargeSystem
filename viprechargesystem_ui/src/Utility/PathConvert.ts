export const convert = (key: number)=> {
    switch (key) {
        case 0:
            return '/index'
        case 1:
            return '/vip'
        case 2:
            return '/message'
        case 3:
            return '/me'
    }
}

export const convertReverse = (key: string)=> {
    switch (key) {
        case '/index':
            return 0
        case '/vip':
            return 1
        case '/message':
            return 2
        case '/me':
            case '/storebasemessage':
            case '/setting':
            case '/personal':
            return 3
    }
}