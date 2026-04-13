export const DateConvert = (date:Date) =>{
    var strDate = date.toString().replace('T', ' ');
    strDate = strDate.split('.')[0];
    return strDate;
}