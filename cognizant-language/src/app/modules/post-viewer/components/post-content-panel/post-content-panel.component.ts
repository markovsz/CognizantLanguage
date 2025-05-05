import { AfterViewInit, Component, ElementRef, Input, QueryList, Renderer2, ViewChild, ViewChildren } from '@angular/core';
import { map, Observable, Subject } from 'rxjs';
import { SelectionPair } from '../../../../shared/models/post-viewer/selection-pair';
import { CreatePhraseDialogComponent } from '../create-phrase-dialog/create-phrase-dialog.component';
import { DialogService } from 'primeng/dynamicdialog';
import { ContentItem } from 'src/app/shared/models/post-viewer/content-item';
import { PostsService } from 'src/app/shared/services/posts.service';
import { ChosenPostParams } from 'src/app/shared/models/post-viewer/chosen-post-params';
import { ContentItems } from 'src/app/shared/models/post-viewer/content-items';
import { PostSourceType } from 'src/app/shared/enums/post-source-type';

@Component({
  selector: 'app-post-content-panel',
  templateUrl: './post-content-panel.component.html',
  styleUrls: ['./post-content-panel.component.scss']
})
export class PostContentPanelComponent implements AfterViewInit{

  // stores content items
  private contentItems: ContentItems = {items: [], resourceName: ''};

  selectionPos: SelectionPair = {start: 0, end: 0};
  isSelecting = false;
  
  // receives params of a post to be loaded
  @Input() postParams$: Subject<ChosenPostParams>;
  postParams: ChosenPostParams;

  // filtered items to be rendered
  filteredContentItems$: Observable<ContentItem[]>;

  @ViewChild('postContentPanel', {read: ElementRef}) contentPanelView: ElementRef;
  @ViewChildren('postContentItem', {read: ElementRef}) contentItemsView: QueryList<ElementRef>;
  @ViewChild('itemsSelectionRect', {read: ElementRef}) itemsSelectionRectView: ElementRef;
  @ViewChild('itemsSelectionFrame', {read: ElementRef}) itemsSelectionFrameView: ElementRef;

  constructor(
    private postsService: PostsService,
    private dialogService: DialogService,
  ){
  } 

  ngAfterViewInit(): void {
    
    this.postParams$.subscribe((e: ChosenPostParams) => {
      // triggers after content items received
      let callback = (e: ContentItems) => {
        // stores all the items
        this.contentItems = e;

        // stores only filtered items to be rendered
        this.filteredContentItems$ = new Observable<ContentItem[]>(e => {
          e.next(this.contentItems.items)
          e.complete();
        })
        .pipe(
          map(e => e.filter(e => this.filterContentItem(e)))
        )
      }
      this.postParams = e;
      if(e.postSourceType == PostSourceType.External){
        this.postsService
        .getContentItemsByUrl(e.sourceUrl as string)
        .subscribe(e => {
          callback(e);
        });
      }
      else if(e.postSourceType == PostSourceType.Saved){
        this.postsService
        .getContentItemsByPostId(e.postId as string)
        .subscribe(e => {
          callback(e);
        });
      }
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
