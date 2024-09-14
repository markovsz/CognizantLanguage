import { Component, OnInit } from '@angular/core';
import { DialogService } from 'primeng/dynamicdialog';
import { ChoosePostSourceDialogComponent } from '../choose-post-source-dialog/choose-post-source-dialog.component';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-post-viewer-widget',
  templateUrl: './post-viewer-widget.component.html',
  styleUrls: ['./post-viewer-widget.component.scss']
})
export class PostViewerWidgetComponent implements OnInit{
  sourceUrl = ''
  sourceUrlObservable: Subject<string> = new Subject()

  constructor(public dialogService: DialogService){
  }

  ngOnInit(): void {
    this.sourceUrlObservable.next(this.sourceUrl)
  }

  chooseSource(){
    const dialogRef = this.dialogService.open(ChoosePostSourceDialogComponent, {
      header: "Choose url", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '25rem' }
    }); 
    dialogRef.onClose.subscribe((e: string) => {
      console.log(e);
      this.sourceUrl = e;
      this.sourceUrlObservable.next(this.sourceUrl)
    })
  }
}
