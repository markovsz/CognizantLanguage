import { AfterViewInit, Component, Input } from '@angular/core';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { TableRowSelectEvent } from 'primeng/table';
import { TranslatedPhrase } from 'src/app/shared/models/phrases/translated-phrase';
import { PhrasesChoicelistDialogData } from 'src/app/shared/models/post-viewer/phrases-choicelist-dialog-data';
import { PhrasesService } from 'src/app/shared/services/phrases.service';

@Component({
  selector: 'app-existing-phrases-choicelist-dialog',
  templateUrl: './existing-phrases-choicelist-dialog.component.html',
  styleUrls: ['./existing-phrases-choicelist-dialog.component.scss']
})
export class ExistingPhrasesChoicelistDialogComponent implements AfterViewInit { //TranslatedPhrase
  private dialogData: PhrasesChoicelistDialogData
  public phrases: TranslatedPhrase[];
  public selectedPhrase: TranslatedPhrase;
  
  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig,
    private phrasesService: PhrasesService
  ){
  }
  
  ngAfterViewInit(): void {
    this.dialogData = this.config.data;
    this.phrases = this.dialogData.phrases;
  }

  onRowSelect(e: any){
    console.log(e);
    this.ref.close(e.data);
  }

  submit(){
    this.ref.close(this.selectedPhrase);
  }
}
