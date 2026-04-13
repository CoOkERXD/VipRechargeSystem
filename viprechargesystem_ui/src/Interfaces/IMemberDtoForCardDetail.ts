import { ICardForMore } from "./ICardForMore";

export interface IMemberDtoForCardDetail{
    guid: string,
    name: string,
    userName: string,
    imgUrl: string,
    card: ICardForMore
}