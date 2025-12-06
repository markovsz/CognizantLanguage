import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { PostParams } from 'src/app/shared/models/posts/post-params';
import { ParamsService } from 'src/app/shared/services/params.service';

@Component({
  selector: 'app-posts-filter',
  templateUrl: './posts-filter.component.html',
  styleUrls: ['./posts-filter.component.scss']
})
export class PostsFilterComponent implements OnInit{
  @Output() confirm = new EventEmitter<PostParams>();

  public form = new FormGroup({
    content: new FormControl({value: '', disabled: false}),
    resource: new FormControl({value: '', disabled: false}),
  });

  constructor(
    private paramsService: ParamsService, 
    private route: ActivatedRoute){}

  ngOnInit(): void {
    this.route.queryParams.subscribe(queryParams => {
      let postParams: PostParams = {
        page: null,
        size: null
      };
      postParams = this.paramsService.toParamsObject(queryParams, postParams);
      this.form.patchValue({
        content: postParams.content,
        resource: postParams.resourceName
      });
    });
  }

  submit(){
    let params: PostParams = {
      content: this.form.value.content,
      resourceName: this.form.value.resource,
      phraseId: null,
      page: null,
      size: null
    };
    this.confirm.emit(params);
  }
}