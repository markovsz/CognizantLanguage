import { Component, OnInit } from '@angular/core';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-post-viewer-widget',
  templateUrl: './post-viewer-widget.component.html',
  styleUrls: ['./post-viewer-widget.component.scss']
})
export class PostViewerWidgetComponent implements OnInit{
  sourceUrl = ''
  sourceUrlObservable: Subject<string> = new Subject()

  ngOnInit(): void {
    this.sourceUrlObservable.next(this.sourceUrl)
  }
}
