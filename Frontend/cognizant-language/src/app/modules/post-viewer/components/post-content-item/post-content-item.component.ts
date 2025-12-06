import { AfterContentInit, Component, Input } from '@angular/core';
import { Observable, Subject } from 'rxjs';
import { SelectionPair } from '../../../../shared/models/post-viewer/selection-pair';

@Component({
  selector: 'app-post-content-item',
  templateUrl: './post-content-item.component.html',
  styleUrls: ['./post-content-item.component.scss']
})
export class PostContentItemComponent implements AfterContentInit{
  @Input() value: string = '';
  @Input() itemId: number = 0;
  @Input() selectionObserver: Subject<SelectionPair> = new Subject<SelectionPair>();
  @Input() selectedItemObserver: Subject<number> = new Subject<number>();
  @Input() isSelectableObserver: Subject<boolean> = new Subject<boolean>();

  isSelected: boolean = false;
  isSelectable: boolean = true;

  ngAfterContentInit(): void {
    this.selectionObserver.subscribe(e => {
      if(e.start <= this.itemId && this.itemId <= e.end){
        this.select();
      }
      else 
        this.unselect();
    });
  }

  select(){
    if(this.isSelected) return;
    this.isSelected = true;
  }

  unselect(){
    if(!this.isSelected) return;
    this.isSelected = false;
  }

  mouseenter(){
    if(this.isSelected) return;
    this.selectedItemObserver.next(this.itemId);
  }

  mouseleave(){
    if(!this.isSelected) return;
    this.selectedItemObserver.next(-this.itemId);
  }
}
