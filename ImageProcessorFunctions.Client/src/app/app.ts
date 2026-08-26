import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ImageFormUploader } from "./image-form-uploader/image-form-uploader";

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, ImageFormUploader],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('ImageProcessorFunctions.Client');
}
