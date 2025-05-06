import { AfterViewInit, Component, OnInit } from '@angular/core';
import { DialogService } from 'primeng/dynamicdialog';
import { ChoosePostSourceDialogComponent } from '../choose-post-source-dialog/choose-post-source-dialog.component';
import { Subject } from 'rxjs';
import { ChosenPostParams } from 'src/app/shared/models/post-viewer/chosen-post-params';
import { LocalStorageService } from 'src/app/shared/services/local-storage.service';
import { PostSourceType } from 'src/app/shared/enums/post-source-type';
import { PostViewerParams } from 'src/app/shared/models/post-viewer/post-viewer-params';
import { ParamsService } from 'src/app/shared/services/params.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-post-viewer-widget',
  templateUrl: './post-viewer-widget.component.html',
  styleUrls: ['./post-viewer-widget.component.scss']
})
export class PostViewerWidgetComponent implements OnInit, AfterViewInit{
  postParams: ChosenPostParams = {postSourceType: PostSourceType.External, sourceUrl: ''};
  postParams$: Subject<ChosenPostParams> = new Subject();

  isSelectable: boolean = true;
  isSelectable$: Subject<boolean> = new Subject();
  isSaved: boolean = false;
  save$: Subject<boolean> = new Subject();
  isOpen: boolean = false;

  constructor(
    public dialogService: DialogService,
    private paramsService: ParamsService,
    private route: ActivatedRoute
  ){
  }

  ngOnInit(): void {
  }

  ngAfterViewInit(): void {
    this.route.queryParams.subscribe(params => {
     let viewerParams: PostViewerParams = {
       post_type: ''
      };

      viewerParams = this.paramsService.toParamsObject(params, viewerParams);

      let isEnumValue = (Object.values(PostSourceType) as Array<string>).includes(viewerParams.post_type);
      if(isEnumValue == undefined)
        return;
      this.postParams.postSourceType = viewerParams.post_type as PostSourceType;

      this.postParams.postId = viewerParams.post_id;
      this.postParams.sourceUrl = viewerParams.source_url;

      this.postParams$.next(this.postParams);
      this.isSelectable$.next(true);
      this.isOpen = true;
    })
  }

  switchViewerMode(): void {
    this.isSelectable$.subscribe(
      (e: boolean) => this.isSelectable = e
    );
    this.isSelectable$.next(!this.isSelectable);
  }

  savePost(): void {
    this.save$.subscribe(
      (e: boolean) => this.isSaved = e
    );
    this.save$.next(true);
  }

  chooseSource(){
    const dialogRef = this.dialogService.open(ChoosePostSourceDialogComponent, {
      header: "Choose url", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '25rem' }
    }); 
    dialogRef.onClose.subscribe((e) => {
      console.log(e);
      this.postParams.sourceUrl = e.sourceUrl;
      let postParams: ChosenPostParams = {
        postSourceType: PostSourceType.External,
        sourceUrl: e.sourceUrl,
      };
      this.postParams$.next(postParams);
      this.isOpen = true;
    })
  }
}
