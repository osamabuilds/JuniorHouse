import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { ListingImage } from '../../models/listing.model';

/** A server-generated picture with WebP and JPEG sources at every width and explicit dimensions (SEO-07, no layout shift). Nothing renders without sources. */
@Component({
  selector: 'rp-listing-picture',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (view(); as pic) {
      <picture>
        <source type="image/webp" [attr.srcset]="pic.webpSet" [attr.sizes]="sizes()" />
        @if (pic.jpegSet) {
          <source type="image/jpeg" [attr.srcset]="pic.jpegSet" [attr.sizes]="sizes()" />
        }
        <img class="rp-tile-img" [src]="pic.fallback" [attr.width]="pic.width" [attr.height]="pic.height" [alt]="pic.alt" loading="lazy" decoding="async" />
      </picture>
    }
  `,
})
export class ListingPictureComponent {
  readonly image = input<ListingImage | null>(null);
  readonly sizes = input('(min-width: 64rem) 16vw, (min-width: 40rem) 33vw, 40vw');

  protected readonly view = computed(() => {
    const image = this.image();
    if (!image || image.sources.length === 0) return null;
    const pick = image.sources.find((s) => s.width >= 640) ?? image.sources[image.sources.length - 1];
    return {
      alt: image.altText,
      width: image.width,
      height: image.height,
      webpSet: image.sources.map((s) => `${s.webp} ${s.width}w`).join(', '),
      jpegSet: image.sources.filter((s) => s.jpeg).map((s) => `${s.jpeg} ${s.width}w`).join(', '),
      fallback: pick.jpeg ?? pick.webp,
    };
  });
}
