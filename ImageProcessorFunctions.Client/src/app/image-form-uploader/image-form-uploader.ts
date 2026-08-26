import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';

@Component({
  selector: 'app-image-form-uploader',
  imports: [],
  templateUrl: './image-form-uploader.html',
  styleUrl: './image-form-uploader.scss',
})
export class ImageFormUploader {
  protected http = inject(HttpClient);
  protected readonly selectedFile = signal<File | null>(null);
  protected readonly submitting = signal(false);

  protected onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    this.selectedFile.set(input.files?.[0] ?? null);
  }

  protected submitImageForm(event: Event) {
    event.preventDefault();

    const file = this.selectedFile();
    if (!file || this.submitting()) {
      return;
    }

    const formData = new FormData();
    formData.append('file', file, file.name);

    this.submitting.set(true);
    this.http.post<{ message: string; blobUrl: string }>(`http://localhost:7071/api/UploadImage`, formData).subscribe({
      next: (result) => {
        console.log('Uploaded image: ', result);
        this.submitting.set(false);
      },
      error: (err) => {
        console.error('Upload failed: ', err);
        this.submitting.set(false);
      },
    });
  }
}
