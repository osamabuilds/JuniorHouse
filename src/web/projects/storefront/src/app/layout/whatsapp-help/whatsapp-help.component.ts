import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Store } from '@ngrx/store';
import { selectBrand } from '../../features/storefront/site-settings';
import { IconComponent } from '../../shared/ui/icon/icon.component';
import { whatsappLink } from '../../shared/utils/whatsapp';

/** Floating "Size help" button (design v10.5 Pages.md, proposal approved by the owner 2026-12-05). The number is a Storefront setting; with none, nothing renders. */
@Component({
  selector: 'rp-whatsapp-help',
  imports: [IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (link(); as wa) {
      <div class="rp-wa-wrap">
        <a class="rp-wa" [href]="wa.href" rel="noopener noreferrer" target="_blank" aria-label="Size help on WhatsApp">
          <rp-icon name="chat" />
          <span>Size help</span>
        </a>
      </div>
    }
  `,
})
export class WhatsappHelpComponent {
  private readonly brand = inject(Store).selectSignal(selectBrand);
  protected readonly link = computed(() => whatsappLink(this.brand().whatsapp));
}
