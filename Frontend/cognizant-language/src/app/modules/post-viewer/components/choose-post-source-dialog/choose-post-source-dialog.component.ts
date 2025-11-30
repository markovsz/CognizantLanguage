import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { DynamicDialogRef } from 'primeng/dynamicdialog';

@Component({
  selector: 'app-choose-post-source-dialog',
  templateUrl: './choose-post-source-dialog.component.html',
  styleUrls: ['./choose-post-source-dialog.component.scss']
})
export class ChoosePostSourceDialogComponent{
  public form = new FormGroup({
    url: new FormControl(''),
  });

  constructor(
    public ref: DynamicDialogRef
  ){
  }

  confirm(){
    this.ref.close({
      sourceUrl: this.form.value.url,
    });
  }
}
