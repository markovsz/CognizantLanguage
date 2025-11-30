import { Injectable } from '@angular/core';
import { Params } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class ParamsService {
  constructor(){
  }

  public toParamsString(params: Params): string {
    let paramsString: string = ''
      Object.keys(params).forEach(key => {
        const paramValue = params[key];
        console.log(key, paramValue);
        paramsString += `${key}=${paramValue}&`
      });
      if (paramsString.endsWith("&")) {
        paramsString = paramsString.slice(0, -1);
      }
      return paramsString;
  }

  public toParamsObject(params: Params, paramsObj: any): any {
      Object.keys(params).forEach(key => {
        console.log(key)
        paramsObj[key] = params[key]
      });
      return paramsObj;
  }
}
