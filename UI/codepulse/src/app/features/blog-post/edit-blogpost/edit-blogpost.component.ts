import { Component, OnDestroy, OnInit } from '@angular/core';
import { tick } from '@angular/core/testing';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable, Subscription } from 'rxjs';
import { BlogPostService } from '../services/blog-post.service';
import { BlogPost } from '../models/blog-post.model';
import { CategoryService } from '../../category/services/category.service';
import { Category } from '../../category/models/category.model';
import { UpdateBlogPost } from '../models/update-blog-post.model';
import { ImageService } from 'src/app/shared/components/image-selector/image.service';

@Component({
  selector: 'app-edit-blogpost',
  templateUrl: './edit-blogpost.component.html',
  styleUrls: ['./edit-blogpost.component.css']
})
export class EditBlogpostComponent implements OnInit, OnDestroy{

  id: string | null = null;
  routeSubcription?: Subscription;
  getBlogPostSubcription?: Subscription;
  updateBlogPostSubcription?: Subscription;
  deleteBlogPostSubcription?: Subscription;
  imageSelectSubscription?: Subscription;


  model?: BlogPost;
  categories$?: Observable<Category[]>;
  selectedCategories?: string[]
  isImageSelectorVisible: boolean = false;
  /**
   *
   */
  constructor(private route:ActivatedRoute, private blogPostService: BlogPostService, private categoryService: CategoryService,
    private router: Router,
    private imageService: ImageService
  ) {
    
  }

  ngOnInit(): void {

    this.categories$ = this.categoryService.getAllCategories();

    this.routeSubcription = this.route.paramMap.subscribe({
      next: (params) =>{

        this.id = params.get('id');

        // GET BLOGPOST FROM API
        if(this.id){          
          this.getBlogPostSubcription = this.blogPostService.getBlogPostById(this.id).subscribe({
            next: (response) => {
              this.model = response;              
              this.selectedCategories = response.categories.map(x => x.id);              
            }
          })
        }

        this.imageSelectSubscription = this.imageService.onSelectImage().subscribe({
          next: (response) => {
            if (this.model) {
              this.model.featuredImageUrl = response.url;
              this.isImageSelectorVisible = false;
            }
          }
        })
        
      }
    })
  }

  onFormSubmit(): void{

    //CONVERT THIS MODEL TO REQUEST OBJECT
    if (this.model && this.id) {
      var updateBlogPost: UpdateBlogPost = {
        author: this.model.author,
        content: this.model.content,
        featuredImageUrl: this.model.featuredImageUrl,
        title: this.model.title,
        publishedDate: this.model.publishedDate,
        isVisible: this.model.isVisible,
        shortDescription: this.model.shortDescription,
        urlHandle: this.model.urlHandle,
        categories: this.selectedCategories ?? [],
      }

      this.updateBlogPostSubcription = this.blogPostService.updateBlogPost(this.id, updateBlogPost).subscribe({
        next: (response) => {
          this.router.navigateByUrl('/admin/blogposts');
        }
      })


    }
  }

  onDelete(): void{
    if (this.id) {
      //call service and delete blogpost
      this.deleteBlogPostSubcription = this.blogPostService.deleteBlogPost(this.id).subscribe({
        next: (response) => {
          this.router.navigateByUrl('/admin/blogposts');
        }
      })
      
    }
  }

  openImageSelector(): void{
    this.isImageSelectorVisible = true;
  }

  closeImageSelector(): void{
    this.isImageSelectorVisible = false;

  }

  ngOnDestroy(): void {
    this.routeSubcription?.unsubscribe();
    this.getBlogPostSubcription?.unsubscribe();
    this.updateBlogPostSubcription?.unsubscribe();
    this.deleteBlogPostSubcription?.unsubscribe();
    this.imageSelectSubscription?.unsubscribe();
  }
}
