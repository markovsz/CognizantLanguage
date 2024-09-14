import { AfterContentInit, Component, ElementRef, Input, QueryList, Renderer2, ViewChild, ViewChildren } from '@angular/core';
import { map, Observable, Subject } from 'rxjs';
import { SelectionPair } from '../../../../shared/models/post-viewer/selection-pair';
import { CreatePhraseDialogComponent } from '../create-phrase-dialog/create-phrase-dialog.component';
import { DialogService } from 'primeng/dynamicdialog';
import { ContentItem } from 'src/app/shared/models/post-viewer/content-item';
import { PostsService } from 'src/app/shared/services/posts.service';

@Component({
  selector: 'app-post-content-panel',
  templateUrl: './post-content-panel.component.html',
  styleUrls: ['./post-content-panel.component.scss']
})
export class PostContentPanelComponent implements AfterContentInit{
  private contentItems: ContentItem[] = [];

  selectionPos: SelectionPair = {start: 0, end: 0};
  isSelecting = false;
  selectionObserver: Subject<SelectionPair> = new Subject<SelectionPair>(); //sends range of items to select
  selectedItemObserver: Subject<number> = new Subject<number>(); //for items, that are hovered now
  isPhraseConfActive: boolean = false;
  isFrameActive = false;
  isCreatePhraseDialogOpened = false;

  sourceUrl: string = '';
  @Input() sourceUrl$: Subject<string>;

  filteredContentItems$: Observable<ContentItem[]>;
  contentItems$: Observable<ContentItem[]>;

  @ViewChild('postContentPanel', {read: ElementRef}) contentPanelView: ElementRef;
  @ViewChildren('postContentItem', {read: ElementRef}) contentItemsView: QueryList<ElementRef>;
  @ViewChild('itemsSelectionRect', {read: ElementRef}) itemsSelectionRectView: ElementRef;
  @ViewChild('itemsSelectionFrame', {read: ElementRef}) itemsSelectionFrameView: ElementRef;

  constructor(private renderer: Renderer2,
    private postsService: PostsService,
    public dialogService: DialogService){
  }

  ngAfterContentInit(): void {
    this.sourceUrl$.subscribe(e => {
      this.sourceUrl = e;
      this.postsService
      .getContentItems({url: this.sourceUrl, resource: 'reddit'})
      .subscribe(e => {
        this.contentItems = e;
        this.filteredContentItems$ = new Observable<ContentItem[]>(e => {
          e.next(this.contentItems)
          e.complete();
        })
        .pipe(
          map(e => e.filter(e => this.filterContentItem(e)))
        )
      });
    });
    
    this.selectedItemObserver.subscribe(e => {
      if(e > 0 && this.isSelecting){
        this.selectionPos.end = e;
        this.selectionObserver.next({start: this.selectionPos.start, end: this.selectionPos.end});
      } 
    });
  }

  private filterContentItem(item: ContentItem) : boolean {
    return item.value != ' ';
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

  private combineSelectedItems(): string{
    let selectedItems = this.contentItems.filter(e => this.selectionPos.start <= e.position && e.position <= this.selectionPos.end);
    let res = selectedItems.reduce<string>((acc, cur) => acc + cur.value, '');
    return res;
  }

  public confirmSelection(e: Event){
    const dialogRef = this.dialogService.open(CreatePhraseDialogComponent, {
      header: "Add New Phrase", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '25rem' },
      data: {
        phraseText: this.combineSelectedItems()
      }
    });
  }

  public preventMousedown(e: Event){
    e.stopPropagation();
  }

  public preventMouseup(e: Event){
    e.stopPropagation();
  }
}
