import { inject, Injectable } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { BrandService } from './brand.service';

/** Sets the browser tab title as "Page · Brand". */
@Injectable({ providedIn: 'root' })
export class PageTitle {
  private readonly title = inject(Title);
  private readonly brand = inject(BrandService);

  set(pageTitle?: string): void {
    const brandName = this.brand.brand().name;
    this.title.setTitle(pageTitle ? `${pageTitle} · ${brandName}` : brandName);
  }
}

/** Applies each route's `title` through {@link PageTitle}. */
@Injectable()
export class BrandTitleStrategy extends TitleStrategy {
  private readonly pageTitle = inject(PageTitle);

  override updateTitle(snapshot: RouterStateSnapshot): void {
    this.pageTitle.set(this.buildTitle(snapshot));
  }
}
