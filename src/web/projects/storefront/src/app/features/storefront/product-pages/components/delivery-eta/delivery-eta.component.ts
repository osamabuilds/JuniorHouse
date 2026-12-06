import { ChangeDetectionStrategy, Component, computed, input, signal } from '@angular/core';
import { DeliveryRule } from '../../../../../shared/models/site-settings.model';
import { IconComponent } from '../../../../../shared/ui/icon/icon.component';
import { deliveryEstimate } from '../../utils/delivery-estimate.util';

/** The delivery estimate under the buy button (design system: rp-eta). Figures come from the delivery rules in the settings; with none, nothing shows. */
@Component({
  selector: 'rp-delivery-eta',
  imports: [IconComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (estimate(); as e) {
      <div class="rp-eta">
        <rp-icon name="truck" />
        <b>{{ e.headline }}</b>
        <span>
          {{ e.detail }}
          <label class="rp-eta__city">
            <span class="sr-only">Delivery city</span>
            <select [value]="city() ?? ''" (change)="choose($event)">
              <option value="">Choose city</option>
              @for (name of e.cities; track name) {
                <option [value]="name" [selected]="name === city()">{{ name }}</option>
              }
            </select>
          </label>
        </span>
      </div>
    }
  `,
  styles: `
    .rp-eta__city { display: inline-block; margin-left: var(--space-2); }
    .rp-eta__city select { min-height: 44px; padding: 0 var(--space-2); border: 1px solid var(--line-strong); border-radius: var(--radius-sm); background: var(--surface); color: var(--ink); font: 400 13px/18px var(--font-sans); }
    .rp-eta__city select:focus-visible { outline: 2px solid var(--focus); outline-offset: 2px; }
  `,
})
export class DeliveryEtaComponent {
  readonly rules = input.required<readonly DeliveryRule[]>();
  protected readonly city = signal<string | null>(null);
  protected readonly estimate = computed(() => deliveryEstimate(this.rules(), this.city()));

  protected choose(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.city.set(value === '' ? null : value);
  }
}
