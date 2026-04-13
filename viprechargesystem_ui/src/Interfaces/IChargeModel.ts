export interface IChargeModel{
    cardId:number,
    money:number | null,
    times:number | null,
    expirationTime:Date,
    isRecharge: boolean,
    userId: number
}