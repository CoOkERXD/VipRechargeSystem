import { IWriteOffDto } from "./IWriteOffDto";

export interface ICardWriteOffDto{
    writeOffDtos: IWriteOffDto[],
    sumMoney: number,
    chargeCount: number,
    debitCount: number,
    memberId: number,
    cardId: number
}