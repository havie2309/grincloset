import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, ElementRef, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProductService } from '../core/services/product';
import { Product, ProductImageSuggestion } from '../models/product';
import { CatalogImagePipe } from '../shared/catalog-image.pipe';

@Component({
  selector: 'app-admin-product-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule, CatalogImagePipe],
  templateUrl: './admin-product-form.html',
  styleUrl: './admin-product-form.scss'
})
export class AdminProductForm implements OnInit, OnDestroy {
  readonly categoryOptions = ['Clothes', 'Bags', 'School', 'Kitchen Stuff', 'Appliances', 'Jewlery', 'Other'];
  readonly brandOptions = ['Campus Core', 'Study Standard', 'Hallway Co', 'After Class', 'Step Up', 'Home Basics', 'Bright Start', 'School Supply Drive', 'Community Drop'];

  @ViewChild('cameraVideo') private cameraVideoRef?: ElementRef<HTMLVideoElement>;
  @ViewChild('cameraFallbackInput') private cameraFallbackInput?: ElementRef<HTMLInputElement>;

  isEditMode = false;
  productId = 0;
  loading = false;
  error = '';
  classifyLoading = false;
  classifyError = '';
  imagePreviewUrl = '';
  selectedImageFile: File | null = null;
  suggestion: ProductImageSuggestion | null = null;

  cameraModalOpen = false;
  cameraHint = '';
  private cameraStream: MediaStream | null = null;

  form;

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.form = this.fb.group({
      name: ['', Validators.required],
      brand: ['Community Drop', Validators.required],
      category: ['Clothes', Validators.required],
      description: ['', Validators.required],
      price: [0, [Validators.required, Validators.min(0)]],
      stockQuantity: [1, [Validators.required, Validators.min(0)]],
      imageUrl: ['']
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');

    if (id) {
      this.isEditMode = true;
      this.productId = +id;
      this.loadProduct();
    }
  }

  ngOnDestroy(): void {
    this.clearPreviewUrl();
    this.stopCameraStream();
  }

  async openTakePhoto(): Promise<void> {
    this.cameraHint = '';
    if (!navigator.mediaDevices?.getUserMedia) {
      this.openCameraFallbackPicker();
      return;
    }
    try {
      this.cameraStream = await this.requestCameraStream();
      this.cameraModalOpen = true;
      setTimeout(() => this.attachStreamToVideo(), 0);
    } catch {
      this.cameraStream = null;
      this.openCameraFallbackPicker();
    }
  }

  private async requestCameraStream(): Promise<MediaStream> {
    try {
      return await navigator.mediaDevices.getUserMedia({
        video: { facingMode: { ideal: 'environment' } },
        audio: false
      });
    } catch {
      return await navigator.mediaDevices.getUserMedia({ video: true, audio: false });
    }
  }

  closeCameraModal(): void {
    const video = this.cameraVideoRef?.nativeElement;
    if (video) {
      video.srcObject = null;
    }
    this.stopCameraStream();
    this.cameraModalOpen = false;
    this.cameraHint = '';
  }

  onCameraBackdrop(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.closeCameraModal();
    }
  }

  confirmCameraCapture(): void {
    const video = this.cameraVideoRef?.nativeElement;
    if (!video || video.readyState < 2) {
      this.cameraHint = 'Wait for the preview to appear, then try again.';
      return;
    }
    const w = video.videoWidth;
    const h = video.videoHeight;
    if (!w || !h) {
      this.cameraHint = 'Camera is still starting. Try again in a moment.';
      return;
    }
    const canvas = document.createElement('canvas');
    canvas.width = w;
    canvas.height = h;
    const ctx = canvas.getContext('2d');
    if (!ctx) {
      return;
    }
    ctx.drawImage(video, 0, 0, w, h);
    canvas.toBlob(
      blob => {
        if (!blob) {
          this.cameraHint = 'Could not capture this frame. Try again.';
          return;
        }
        const file = new File([blob], `donation-capture-${Date.now()}.jpg`, {
          type: 'image/jpeg'
        });
        this.closeCameraModal();
        this.processSelectedFile(file);
      },
      'image/jpeg',
      0.92
    );
  }

  loadProduct(): void {
    this.loading = true;
    this.error = '';

    this.productService.getProduct(this.productId).subscribe({
      next: product => {
        this.form.patchValue({
          name: product.name,
          brand: product.brand ?? 'Community Drop',
          category: product.category ?? 'Clothes',
          description: product.description,
          price: product.price,
          stockQuantity: product.stockQuantity,
          imageUrl: product.imageUrl ?? ''
        });
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load product';
        this.loading = false;
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const imageUrlTrimmed = (this.form.value.imageUrl || '').trim();
    if (
      !this.isEditMode &&
      !this.selectedImageFile &&
      !imageUrlTrimmed
    ) {
      this.error = 'Add a photo (Take Photo / Upload Photo) or paste an image link below.';
      return;
    }

    const product: Product = {
      id: this.productId,
      name: this.form.value.name!,
      brand: this.form.value.brand!,
      category: this.form.value.category!,
      description: this.form.value.description!,
      price: Number(this.form.value.price),
      stockQuantity: Number(this.form.value.stockQuantity),
      imageUrl: imageUrlTrimmed || null
    };

    this.loading = true;
    this.error = '';

    const request = this.isEditMode
      ? this.selectedImageFile
        ? this.productService.updateProductWithUpload(
            this.productId,
            this.buildUploadFormData(product, this.selectedImageFile)
          )
        : this.productService.updateProduct(this.productId, product)
      : this.selectedImageFile
        ? this.productService.uploadAdminProduct(this.buildUploadFormData(product, this.selectedImageFile))
        : this.productService.createProduct(product);

    request.subscribe({
      next: () => {
        this.router.navigate(['/admin/products']);
      },
      error: (err: HttpErrorResponse) => {
        const fallback = this.isEditMode
          ? 'Failed to update product'
          : 'Failed to create product';
        this.error = this.extractErrorMessage(err, fallback);
        this.loading = false;
      }
    });
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) return;

    input.value = '';
    this.processSelectedFile(file);
  }

  clearSelectedImage(): void {
    this.selectedImageFile = null;
    this.suggestion = null;
    this.classifyError = '';
    this.clearPreviewUrl();
  }

  private classifySelectedImage(): void {
    if (!this.selectedImageFile) return;

    this.classifyLoading = true;
    this.classifyError = '';

    this.productService.classifyImage(this.selectedImageFile).subscribe({
      next: suggestion => {
        this.suggestion = suggestion;
        this.form.patchValue({
          name: suggestion.name,
          brand: suggestion.brand,
          category: suggestion.category,
          description: suggestion.description
        });
        this.classifyLoading = false;
      },
      error: () => {
        this.classifyError = 'Could not auto-categorize this photo. You can still fill the form manually.';
        this.classifyLoading = false;
      }
    });
  }

  private buildUploadFormData(product: Product, file: File): FormData {
    const formData = new FormData();
    formData.append('name', product.name);
    formData.append('brand', product.brand ?? 'Community Drop');
    formData.append('category', product.category ?? 'Clothes');
    formData.append('description', product.description);
    formData.append('price', String(product.price));
    formData.append('stockQuantity', String(product.stockQuantity));
    formData.append('image', file);
    return formData;
  }

  private setPreviewUrl(file: File): void {
    this.clearPreviewUrl();
    this.imagePreviewUrl = URL.createObjectURL(file);
  }

  private attachStreamToVideo(): void {
    const video = this.cameraVideoRef?.nativeElement;
    if (!video || !this.cameraStream) {
      return;
    }
    video.srcObject = this.cameraStream;
    void video.play().catch(() => {
      this.cameraHint = 'Allow camera access in your browser if the preview stays blank.';
    });
  }

  private openCameraFallbackPicker(): void {
    setTimeout(() => {
      const input = this.cameraFallbackInput?.nativeElement;
      if (!input) {
        return;
      }
      input.value = '';
      input.click();
    }, 0);
  }

  private stopCameraStream(): void {
    if (this.cameraStream) {
      this.cameraStream.getTracks().forEach(t => t.stop());
      this.cameraStream = null;
    }
  }

  private processSelectedFile(file: File): void {
    this.selectedImageFile = file;
    this.suggestion = null;
    this.classifyError = '';
    this.setPreviewUrl(file);
    if (!this.isEditMode) {
      this.classifySelectedImage();
    }
  }

  private clearPreviewUrl(): void {
    if (this.imagePreviewUrl) {
      URL.revokeObjectURL(this.imagePreviewUrl);
      this.imagePreviewUrl = '';
    }
  }

  private extractErrorMessage(err: HttpErrorResponse, fallback: string): string {
    const errorBody = err.error;

    if (typeof errorBody === 'string' && errorBody.trim()) {
      return errorBody.trim();
    }

    if (errorBody && typeof errorBody === 'object') {
      if (typeof errorBody.details === 'string' && errorBody.details.trim()) {
        return errorBody.details.trim();
      }

      if (typeof errorBody.message === 'string' && errorBody.message.trim()) {
        return errorBody.message.trim();
      }
    }

    return fallback;
  }
}
