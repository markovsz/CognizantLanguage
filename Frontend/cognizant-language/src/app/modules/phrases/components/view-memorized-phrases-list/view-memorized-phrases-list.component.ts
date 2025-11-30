import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ParamsService } from 'src/app/shared/services/params.service';
import { MemorizedPhraseParams } from 'src/app/shared/models/phrases/memorized-phrase-params';

@Component({
  selector: 'app-view-memorized-phrases-list',
  templateUrl: './view-memorized-phrases-list.component.html',
  styleUrls: ['./view-memorized-phrases-list.component.scss']
})
export class ViewMemorizedPhrasesListComponent implements OnInit{
  public params: MemorizedPhraseParams;

  constructor(
    private paramsService: ParamsService,
    private route: ActivatedRoute,
  ){
  }

  ngOnInit(): void{
    this.route.queryParams.subscribe(queryParams => {
      console.log(queryParams);
      this.params = this.paramsService.toParamsObject(queryParams, this.params);
    })

  }
}
