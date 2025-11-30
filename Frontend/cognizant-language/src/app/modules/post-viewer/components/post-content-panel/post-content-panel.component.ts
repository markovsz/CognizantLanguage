import { AfterViewInit, Component, ElementRef, Input, QueryList, Renderer2, ViewChild, ViewChildren } from '@angular/core';
import { map, Observable, Subject } from 'rxjs';
import { SelectionPair } from '../../../../shared/models/post-viewer/selection-pair';
import { CreatePhraseDialogComponent } from '../create-phrase-dialog/create-phrase-dialog.component';
import { DialogService } from 'primeng/dynamicdialog';
import { ContentItem } from 'src/app/shared/models/post-viewer/content-item';
import { PostsService } from 'src/app/shared/services/posts.service';
import { ChosenPostParams } from 'src/app/shared/models/post-viewer/chosen-post-params';
import { ContentItems } from 'src/app/shared/models/post-viewer/content-items';
import { ExistingPhrasesChoicelistDialogComponent } from '../existing-phrases-choicelist-dialog/existing-phrases-choicelist-dialog.component';
import { PhrasesService } from 'src/app/shared/services/phrases.service';
import { LanguagesService } from 'src/app/shared/services/languages.service';
import { TranslatedPhrase } from 'src/app/shared/models/phrases/translated-phrase';
import { CreatePhraseDialogData } from 'src/app/shared/models/post-viewer/create-phrase-dialog-data';
import { PhrasesChoicelistDialogData } from 'src/app/shared/models/post-viewer/phrases-choicelist-dialog-data';
import { Language } from 'src/app/shared/models/phrases/language';
import { TranslationSource } from 'src/app/shared/models/phrases/translation-source';
import { LocalStorageService } from 'src/app/shared/services/local-storage.service';
import { CreatePost } from 'src/app/shared/models/posts/create-post';
import { TranslatedPhrasesList } from 'src/app/shared/models/phrases/translated-phrases-list';
import { PostSourceType } from 'src/app/shared/enums/post-source-type';

@Component({
  selector: 'app-post-content-panel',
  templateUrl: './post-content-panel.component.html',
  styleUrls: ['./post-content-panel.component.scss']
})
export class PostContentPanelComponent implements AfterViewInit{

  // stores content items
  private contentItems: ContentItems = {items: [], resourceName: ''};

  
  /* state of the process of selecting items */

  // stores range of selected items (its indexes) including start and end
  // item's index raises from 1..n
  // zero means no item was selected
  // exmaple: {start: 3, end: 1} would mean range of [3, 2, 1]
  //          {start: 9, end: 13} would mean range of [9, 10, 11, 12, 13]
  selectionPos: SelectionPair = {start: 0, end: 0};

  // is in the process of selecting items (if mouse is down but not still up)
  isSelecting = false;

  // sends range of items to be selected to every item
  // if item is in the range, it changes state of itself to 'selected'
  selectionObserver: Subject<SelectionPair> = new Subject<SelectionPair>();

  // receives indexes of items, that is being hovered (mouse cursor enters an item)
  selectedItemObserver: Subject<number> = new Subject<number>();

  // flag of the panel that disables any items selection and drop it if any touch occurs
  isFrameActive: boolean = false;
  
  // receives params of a post to be loaded
  @Input() postParams$: Subject<ChosenPostParams>;
  postParams: ChosenPostParams;

  // receives a command to make all post-content-items selectable/unselectable
  @Input() isSelectable$: Subject<boolean>;
  isSelectable: boolean = false;

  // receives a command from post-viewer-widget to save currently opened post (send it to a server)
  @Input() save$: Subject<boolean>;
  isSaved: boolean = false;

  // filtered items to be rendered
  filteredContentItems$: Observable<ContentItem[]>;

  @ViewChild('postContentPanel', {read: ElementRef}) contentPanelView: ElementRef;
  @ViewChildren('postContentItem', {read: ElementRef}) contentItemsView: QueryList<ElementRef>;
  @ViewChild('itemsSelectionRect', {read: ElementRef}) itemsSelectionRectView: ElementRef;
  @ViewChild('itemsSelectionFrame', {read: ElementRef}) itemsSelectionFrameView: ElementRef;

  private contentPanelResizeObserver: ResizeObserver;

  constructor(
    private renderer: Renderer2,
    private postsService: PostsService,
    private phrasesService: PhrasesService,
    private languagesService: LanguagesService,
    private dialogService: DialogService,
    private localStorageService: LocalStorageService
  ){
  } 

  ngAfterViewInit(): void {

    // recalculates rectangle of every post-content-item's element after window resize
    this.contentPanelResizeObserver = new ResizeObserver(entries => {
      for (let entry of entries) {
        this.recalculateSelectedRect();
      }
    });
    this.contentPanelResizeObserver.observe(this.contentPanelView.nativeElement);
    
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
      // triggers when item is being hovered (mouse cursor enters an item)
      if(e > 0 && this.isSelecting){
        this.selectionPos.end = e;
        // sends every item updated range of items to be selected
        this.selectionObserver.next({start: this.selectionPos.start, end: this.selectionPos.end});
      } 
    });

    this.isSelectable$.subscribe((e: boolean) => {
      this.isSelectable = e;
    });

    this.save$.subscribe((e: boolean) => {
      console.log(e);
      if(e){
        let post: CreatePost = {
          sourceUrl: this.postParams.sourceUrl as string,
          content: this.reduceItems(this.contentItems.items),
        };
        this.postsService.createPost(post)
          .subscribe(e => {
            console.log(e);
          });
      }
      this.isSaved = e;
    });
  }

  // predicate func to filter content items
  private filterContentItem(item: ContentItem) : boolean {
    return item.value != ' ';
  }

  public recalculateSelectedRect(){
    let selectedRect = {
      top: 10000, 
      left: 10000, 
      bottom: -10000, 
      right: -10000
    };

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
  }

  public mousedown(itemId: number){
    if(!this.isSelectable) return;
    this.isSelecting = true;
    this.selectionPos.start = itemId;
    this.selectionPos.end = itemId;
    this.selectionObserver.next({start: itemId, end: itemId});
  }

  public mouseup(){
    if(!this.isSelectable) return;
    this.isSelecting = false;

    if(this.selectionPos.start < 0 && this.selectionPos.end < 0 || this.selectionPos.start > this.selectionPos.end) return;
    this.recalculateSelectedRect();
    this.showOverlay();
  }

  // hides the panel that disables any items selection and drop it if any touch occurs
  public hideOverlay(e: Event){
    this.selectionPos.start = -1;
    this.selectionPos.end = -1;
    this.selectionObserver.next({start: this.selectionPos.start, end: this.selectionPos.end});
    this.isFrameActive = false;
  }

  // shows the panel that disables any items selection and drop it if any touch occurs
  public showOverlay(){
    this.isFrameActive = true;
  }

  private reduceItems(items: ContentItem[]): string{
    let res = items.reduce<string>((acc, cur) => acc + cur.value, '');
    return res;
  }
  
  private reduceSelectedItems(): string{
    let selectedItems = this.contentItems.items.filter(e => this.selectionPos.start <= e.position && e.position <= this.selectionPos.end);
    let res = selectedItems.reduce<string>((acc, cur) => acc + cur.value, '');
    return res;
  }

  public confirmSelection(e: Event){
    let phraseText = this.reduceSelectedItems();

    let defaultTranslationSource: TranslationSource | null = this.localStorageService.getDefaultTranslationSource();
    let defaultTargetLanguage: Language | null = this.localStorageService.getDefaultTargetLanguage();

    if(defaultTranslationSource == null || defaultTargetLanguage == null)
      throw new RangeError('default values are null');

    this.languagesService.detectLanguage({
      text: phraseText,
      translationSource: defaultTranslationSource!.name as string
    }).subscribe(t => {
      this.phrasesService.getTranslatedPhrases({
        phraseId: null,
        phraseText: phraseText,
        sourceLanguage: t.shortName,
        targetLanguage: defaultTargetLanguage!.shortName as string,
      }).subscribe((r: TranslatedPhrasesList) => {

        
        let callback = (data: CreatePhraseDialogData | null) => {
          const dialogRef = this.dialogService.open(CreatePhraseDialogComponent, {
            header: "Add New Phrase", 
            modal: true,
            draggable: false,
            resizable: false,
            style: { width: '30rem' },
            data: data
          }); 
          dialogRef.onClose.subscribe(e => {
    
          })
        }

        if(r.count == 0){
          let createPhraseDialogData: CreatePhraseDialogData = {
            translatedPhrase: {
              id: null,
              phrase: {
                id: null,
                text: phraseText
              },
              sourceLanguage: t,
              targetLanguage: defaultTargetLanguage,
              translation: null,
              translationSource: defaultTranslationSource
            }
          };
          callback(createPhraseDialogData);
        }else{
          let phrasesChoicelistDialogData: PhrasesChoicelistDialogData = {
            phrases: r.list
          };
          const dialogRef = this.dialogService.open(ExistingPhrasesChoicelistDialogComponent, {
            header: "Maybe one of these",
            modal: true,
            draggable: false,
            resizable: false,
            style: { width: '25rem' },
            data: phrasesChoicelistDialogData
          });
          dialogRef.onClose.subscribe((chosenPhrase: TranslatedPhrase) => {
            console.log(chosenPhrase);
            if(chosenPhrase != null){
              let createPhraseDialogData: CreatePhraseDialogData = {
                translatedPhrase: chosenPhrase
              };
              console.log('after existing list ', createPhraseDialogData);
              callback(createPhraseDialogData);
            }
          })
        }
      })
    })
    
  }

  public preventMousedown(e: Event){
    e.stopPropagation();
  }

  public preventMouseup(e: Event){
    e.stopPropagation();
  }
}
