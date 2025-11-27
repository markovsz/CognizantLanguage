import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { PostsRoutingModule } from './posts-routing.module';
import { FieldsetModule } from 'primeng/fieldset';
import { ViewPostsComponent } from './components/view-posts/view-posts.component';
import { PostsListItemComponent } from './components/posts-list-item/posts-list-item.component';
import { PostsListComponent } from './components/posts-list/posts-list.component';
import { CardModule } from 'primeng/card';
import { PostsFilterComponent } from './components/posts-filter/posts-filter.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { InputTextModule } from 'primeng/inputtext';
import { TagModule } from 'primeng/tag';
import { ButtonModule } from 'primeng/button';
import { PaginatorModule } from 'primeng/paginator';


@NgModule({
  declarations: [
    ViewPostsComponent,
    PostsListItemComponent,
    PostsListComponent,
    PostsFilterComponent
  ],
  imports: [
    CommonModule,
    PostsRoutingModule,
    FieldsetModule,
    CardModule,
    FormsModule,    
    ReactiveFormsModule,
    InputTextModule,
    TagModule,
    ButtonModule,
    PaginatorModule
  ],
  exports:[]
})
export class PostsModule { }
