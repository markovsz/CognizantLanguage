import { AfterContentInit, Component, ElementRef, QueryList, Renderer2, ViewChild, ViewChildren } from '@angular/core';
import { Observable, Subject } from 'rxjs';
import { SelectionPair } from '../../../../shared/models/post-viewer/selection-pair';
import { ContentItem } from 'src/app/shared/models/post-viewer/content-item';

@Component({
  selector: 'app-post-content-panel',
  templateUrl: './post-content-panel.component.html',
  styleUrls: ['./post-content-panel.component.scss']
})
export class PostContentPanelComponent implements AfterContentInit{
  origText: string = ''
  words: string[] = ['Lorem', ' ', 'ipsum', ' ', 'dolor', ' ', 'sit', ' ', 'amet', ',', ' ', 'consectetuer', ' ','adipiscing', ' ', 'elit'];
  selectionPos: SelectionPair = {start: 0, end: 0};
  isSelecting = false;
  selectionObserver: Subject<SelectionPair> = new Subject<SelectionPair>(); //sends range of items to select
  selectedItemObserver: Subject<number> = new Subject<number>(); //for items, that are hovered now
  isPhraseConfActive: boolean = false;
  isFrameActive = false;

  filteredContentItems$ = new Observable<ContentItem[]>(e => {
    let items = this.filterContentItems();
    e.next(items);
    e.complete();
  });

  @ViewChild('postContentPanel', {read: ElementRef}) contentPanelView: ElementRef;
  @ViewChildren('postContentItem', {read: ElementRef}) contentItemsView: QueryList<ElementRef>;
  @ViewChild('itemsSelectionRect', {read: ElementRef}) itemsSelectionRectView: ElementRef;
  @ViewChild('itemsSelectionFrame', {read: ElementRef}) itemsSelectionFrameView: ElementRef;

  constructor(private renderer: Renderer2){
  }

  ngAfterContentInit(): void {
    this.selectedItemObserver.subscribe(e => {
      if(e > 0 && this.isSelecting){
        console.log(`selected range [${this.selectionPos.start} - ${this.selectionPos.end}]`);
        this.selectionPos.end = e;
        this.selectionObserver.next({start: this.selectionPos.start, end: this.selectionPos.end});
      } 
    });
  }

  public filterContentItems() : ContentItem[] {
    return this.words
      .map((val, pos): ContentItem => 
        { 
          return {value: val, position: pos + 1}
        })
      .filter(e => e.value != ' ');
  }

  public mousedown(itemId: number){
    this.isSelecting = true;
    this.selectionPos.start = itemId;
    this.selectionPos.end = itemId;
    this.selectionObserver.next({start: itemId, end: itemId});
  }

  public mouseup(){
    this.isSelecting = false;
    let selectedRect = {top: 10000, left: 10000, bottom: -10000, right: -10000};

    if(this.selectionPos.start < 0 && this.selectionPos.end < 0 || this.selectionPos.start > this.selectionPos.end) return;
    this.contentItemsView.forEach(e => {
      const elem = e.nativeElement;
      let curItemId = elem.attributes['ng-reflect-item-id']['nodeValue'];
      if(this.selectionPos.start <= curItemId && curItemId <= this.selectionPos.end){
        const rect = elem.getBoundingClientRect();

        selectedRect.top = Math.min(selectedRect.top, rect.top);
        selectedRect.left = Math.min(selectedRect.left, rect.left);
        selectedRect.bottom = Math.max(selectedRect.bottom, rect.bottom);
        selectedRect.right = Math.max(selectedRect.right, rect.right);
      }
    })

    let selectionRectElem = this.itemsSelectionRectView.nativeElement;
    let selectionFrameElem = this.itemsSelectionFrameView.nativeElement;

    let contentPanelElemRect = this.contentPanelView.nativeElement.getBoundingClientRect();
    let selectedRectWidth = selectedRect.right - selectedRect.left;
    let selectedRectHeight = selectedRect.bottom - selectedRect.top;
    selectedRect.top -= contentPanelElemRect.top;
    selectedRect.left -= contentPanelElemRect.left;

    this.renderer.setStyle(selectionFrameElem, 'top', `${selectedRect.top}px`);
    this.renderer.setStyle(selectionFrameElem, 'left', `${selectedRect.left}px`);
    this.renderer.setStyle(selectionRectElem, 'width', `${selectedRectWidth}px`);
    this.renderer.setStyle(selectionRectElem, 'height', `${selectedRectHeight}px`);

    this.isFrameActive = true;
  }

  public hideOverlay(e: Event){
    this.selectionPos.start = -1;
    this.selectionPos.end = -1;
    this.selectionObserver.next({start: this.selectionPos.start, end: this.selectionPos.end});
    this.isFrameActive = false;
  }

  public showOverlay(){
    this.isFrameActive = true;
  }

  public confirmSelection(e: Event){
  }

  public preventMousedown(e: Event){
    e.stopPropagation();
  }

  public preventMouseup(e: Event){
    e.stopPropagation();
  }
}
