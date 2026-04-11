import { Pipe, PipeTransform } from '@angular/core';
import { environment } from '../../environments/environment';

function buildAssetBaseUrl(): string {
  const apiUrl = environment.apiUrl.trim();

  if (/^https?:\/\//i.test(apiUrl)) {
    try {
      return new URL(apiUrl).origin;
    } catch {
      return '';
    }
  }

  return '';
}

function extractUploadPath(value: string): string | null {
  const normalized = value.replace(/\\/g, '/');
  const uploadsIndex = normalized.toLowerCase().indexOf('/uploads/');

  if (uploadsIndex >= 0) {
    return normalized.slice(uploadsIndex);
  }

  if (normalized.toLowerCase().startsWith('uploads/')) {
    return `/${normalized}`;
  }

  return null;
}

@Pipe({
  name: 'catalogImage',
  standalone: true
})
export class CatalogImagePipe implements PipeTransform {
  private readonly assetBaseUrl = buildAssetBaseUrl();

  transform(value: string | null | undefined, fallback: string): string {
    const trimmed = value?.trim();

    if (!trimmed) {
      return fallback;
    }

    if (trimmed.startsWith('data:')) {
      return trimmed;
    }

    const uploadPath = extractUploadPath(trimmed);
    if (uploadPath) {
      return this.toAssetUrl(uploadPath);
    }

    if (/^https?:\/\//i.test(trimmed)) {
      return trimmed;
    }

    if (trimmed.startsWith('/')) {
      return this.toAssetUrl(trimmed);
    }

    return trimmed;
  }

  private toAssetUrl(path: string): string {
    if (!this.assetBaseUrl) {
      return path;
    }

    return `${this.assetBaseUrl}${path.startsWith('/') ? path : `/${path}`}`;
  }
}
