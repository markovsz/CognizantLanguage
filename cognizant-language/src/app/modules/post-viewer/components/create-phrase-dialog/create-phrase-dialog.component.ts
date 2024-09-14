import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';

@Component({
  selector: 'app-create-phrase-dialog',
  templateUrl: './create-phrase-dialog.component.html',
  styleUrls: ['./create-phrase-dialog.component.scss']
})
export class CreatePhraseDialogComponent implements OnInit{
  public form = new FormGroup({
    phrase: new FormControl(''),
    translation: new FormControl('')
  });
  public isPhraseExisting: boolean;
  public phraseText: string;

  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig){
  }

  ngOnInit(): void {
    let incomingData = this.config.data;
    this.phraseText = incomingData.phraseText;
  }

  confirm(){
    this.ref.close();
  }
}
